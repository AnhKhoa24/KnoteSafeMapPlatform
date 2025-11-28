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
      consumer.Subscribe(_kafka.Topic);

      _logger.LogInformation("Kafka Consumer started on topic {topic}", _kafka.Topic);

      while (!stoppingToken.IsCancellationRequested)
      {
         try
         {
            var cr = consumer.Consume(stoppingToken);
            var dto = JsonSerializer.Deserialize<UpdateUserOnMap>(cr.Message.Value);

            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<KafkaConsumerService>();
            await service.HandleMessageAsync(dto!);
            consumer.Commit(cr);
         }
         catch (ConsumeException ex)
         {
            _logger.LogError("Kafka consume error: {err}", ex.Error.Reason);
         }
      }
   }
}
