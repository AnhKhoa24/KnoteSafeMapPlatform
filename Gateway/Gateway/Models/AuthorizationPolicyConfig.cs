namespace Gateway.Models;

public class AuthorizationPolicyConfig
{
    public string Policy { get; set; } = string.Empty;
    public List<string> RequireRole { get; set; } = new();
}
