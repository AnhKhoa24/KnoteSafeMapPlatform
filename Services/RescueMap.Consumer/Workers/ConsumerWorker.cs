using System.Text.Json;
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
      consumer.Subscribe(new[]
      {
         _kafka.Topic.RescueMap,
         _kafka.Topic.AddRescue
      });

      _logger.LogInformation("\n[Starting] Kafka Consumer started on topics: {topics}",
         $"{_kafka.Topic.RescueMap}, {_kafka.Topic.AddRescue}\n");


      while (!stoppingToken.IsCancellationRequested)
      {
         try
         {
            var cr = consumer.Consume(stoppingToken);
            var topic = cr.Topic;

            using (var scope = _scopeFactory.CreateScope())
            {
               var handler = scope.ServiceProvider.GetRequiredService<KafkaConsumerService>();
               if (topic == _kafka.Topic.RescueMap)
               {
                  var userOnMap = JsonSerializer.Deserialize<UpdateUserOnMap>(cr.Message.Value);
                  await handler.HandleMessageAsync(userOnMap);
               }
               else if (topic == _kafka.Topic.AddRescue)
               {
                  var rescueReq = JsonSerializer.Deserialize<RescueRequest>(cr.Message.Value);
                  await handler.AddRescue(rescueReq);
               }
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
