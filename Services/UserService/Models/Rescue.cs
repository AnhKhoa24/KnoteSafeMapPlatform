// Version 1.0.2
using Microsoft.Extensions.Configuration.UserSecrets;

namespace UserService.Models;

public class Rescue
{
   public Guid Id { get; set; } = Guid.NewGuid();
   public Guid RescueUserId { get; set; }
   public string? RescueUserName { get; set; }
   public string? RescueUserPhone { get; set; }
   public string? RescueUserMail { get; set; }
   public Guid VictimUserId { get; set; }
   public string? VictimUserName { get; set; }
   public string? VictimUserPhone { get; set; }
   public string? VictimUserMail { get; set; }
   public string Status { get; set; } = null!;
   public string? Notes { get; set; }
   public string? CancelReason { get; set; }
   public DateTime? UpdatedAt { get; set; }
   public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
   public double? DistanceValue {get; set; }
   public string? DistanceUnit {get; set; }
   public string? Route {get; set;}
   public bool? Confirm {get; set;}
   public DateTime? ConfirmAt {get; set;}
}

public class RescueStatus
{
   public const string Pending = "Pending";
   public const string InProgress = "InProgress";
   public const string Success = "Success";
   public const string Cancel = "Cancel";
}