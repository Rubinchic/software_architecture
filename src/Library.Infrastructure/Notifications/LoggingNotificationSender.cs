using Library.Application.Notifications;
using Microsoft.Extensions.Logging;

namespace Library.Infrastructure.Notifications;

/// <summary>Заглушка поштового сервісу: замість надсилання листа пише його в лог.</summary>
public sealed class LoggingNotificationSender(ILogger<LoggingNotificationSender> logger) : INotificationSender
{
    public Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        logger.LogInformation("[EMAIL] to: {To} | {Subject} | {Body}", to, subject, body);
        return Task.CompletedTask;
    }
}
