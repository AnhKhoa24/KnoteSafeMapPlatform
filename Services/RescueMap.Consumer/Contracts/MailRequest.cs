namespace Rescuemap.consumer.Contracts;

public record MailRequest(
   string To,
   string Subject,
   string Body,
   bool IsHtml = true
);
