using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using UserService.Contracts;

namespace UserService.Services;

public interface IKafkaProducerService
{
    Task ProduceAsync<T>(T data, string? key = null);
}

public class KafkaProducerService : IKafkaProducerService
{
    private readonly IProducer<string, string> _producer;
    private readonly KafkaSettings _settings;

    public KafkaProducerService(IOptions<KafkaSettings> options)
    {
        _settings = options.Value;

        var config = new ProducerConfig
        {
            BootstrapServers = _settings.BootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true,
            MessageSendMaxRetries = 10,
            RetryBackoffMs = 100,
            LingerMs = 10,
            BatchSize = 64_000,      
            SocketKeepaliveEnable = true
        };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task ProduceAsync<T>(T data, string? key = null)
    {
        string json = JsonSerializer.Serialize(data);

        var message = new Message<string, string>
        {
            Key = key ?? Guid.NewGuid().ToString(),
            Value = json
        };

        try
        {
            await _producer.ProduceAsync(_settings.Topic, message);
        }
        catch (ProduceException<string, string> ex)
        {
            Console.WriteLine($"Kafka error: {ex.Error.Reason}");
            throw;
        }
    }
}
