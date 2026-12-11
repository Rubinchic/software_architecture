using Library.Application.Common;
using Library.Application.Notifications;

namespace Library.Application.Tests;

public sealed class FakeClock : IClock
{
    public DateTime Now { get; set; } = new(2026, 11, 1, 10, 0, 0);
}

public sealed class FakeNotificationSender : INotificationSender
{
    public List<(string To, string Subject)> Sent { get; } = [];

    public Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        Sent.Add((to, subject));
        return Task.CompletedTask;
    }
}
