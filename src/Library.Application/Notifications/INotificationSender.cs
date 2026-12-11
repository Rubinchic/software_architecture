namespace Library.Application.Notifications;

/// <summary>Порт для надсилання повідомлень читачам (email, SMS тощо).</summary>
public interface INotificationSender
{
    Task SendAsync(string to, string subject, string body, CancellationToken ct = default);
}
