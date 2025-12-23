using Confluent.Kafka;
using Microsoft.Extensions.Options;
using Rescuemap.consumer.Models;
using Rescuemap.consumer.Services;

namespace Rescuemap.consumer.Workers;

public class ConsumerWorker : BackgroundService
{
   private readonly KafkaSettings _kafka;
   private readonly IServiceScopeFactory _scopeFactory;
   private readonly ILogger<ConsumerWorker> _logger;

   public ConsumerWorker(
       IOptions<KafkaSettings> kafkaSettings,
       IServiceScopeFactory scopeFactory,
       ILogger<ConsumerWorker> logger)
   {
      _kafka = kafkaSettings.Value;
      _scopeFactory = scopeFactory;
      _logger = logger;
   }

   protected override async Task ExecuteAsync(CancellationToken stoppingToken)
   {
      var config = new ConsumerConfig
      {
         BootstrapServers = _kafka.BootstrapServers,
         GroupId = _kafka.GroupId,
         AutoOffsetReset = AutoOffsetReset.Earliest,
         EnableAutoCommit = false
      };

      using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
      var topics = typeof(KafkaTopics).GetProperties()
                        .Select(p => (string)p.GetValue(_kafka.Topic)!).ToArray();

      consumer.Subscribe(topics);
      _logger.LogInformation("[Starting] Kafka Consumer started on topics: {Topics}", string.Join(", ", topics));


      while (!stoppingToken.IsCancellationRequested)
      {
         try
         {
            var cr = consumer.Consume(stoppingToken);
            var topic = cr.Topic;

            using (var scope = _scopeFactory.CreateScope())
            {
               var handler = scope.ServiceProvider.GetRequiredService<KafkaConsumerService>();
               
               await (topic switch
               {
                  var t when t == _kafka.Topic.UpdateRescue => handler.ChangeRescueStatus(cr.Message.Value),
                  var t when t == _kafka.Topic.RescueMap => handler.UpdateUserStatus(cr.Message.Value),
                  var t when t == _kafka.Topic.AddRescue => handler.AddRescue(cr.Message.Value),
                  var t when t == _kafka.Topic.InboxMessage => handler.SendMessge(cr.Message.Value),
                  var t when t == _kafka.Topic.Location => handler.UpdateLocation(cr.Message.Value),
                  // var t when t == _kafka.Topic.OfflineEvent => handler.OfflineBussiness(cr.Message.Value),
                  _ => Task.CompletedTask 
               });

            }

            consumer.Commit(cr);
         }
         catch (ConsumeException ex)
         {
            _logger.LogError("Kafka consume error: {err}", ex.Error.Reason);
         }
      }
   }
}
