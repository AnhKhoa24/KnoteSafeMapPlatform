namespace Rescuemap.consumer.Models;
public class KafkaSettings
{
    public string BootstrapServers { get; set; } = null!;
    public KafkaTopics Topic { get; set; } = null!;
    public string GroupId { get; set; } = null!;
}

public class KafkaTopics
{
    public string RescueMap { get; set; } = null!;
    public string AddRescue { get; set; } = null!;
    public string UpdateRescue { get; set; } = null!;
    public string InboxMessage { get; set; } = null!;
    public string Location { get; set; } = null!;
    public string OfflineEvent { get; set; } = null!;
}