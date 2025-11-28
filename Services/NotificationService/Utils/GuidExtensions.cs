namespace NotificationService.Utils;

public static class GuidExtensions
{
    public static Guid ToGuid(this string? input)
    {
        return Guid.TryParse(input, out var guid) 
            ? guid 
            : Guid.Empty;
    }
}
