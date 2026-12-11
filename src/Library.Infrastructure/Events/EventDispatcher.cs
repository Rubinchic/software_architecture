using Library.Application.Events;
using Library.Domain.SharedKernel;
using Microsoft.Extensions.Logging;

namespace Library.Infrastructure.Events;

internal interface IEventDispatcher
{
    Task DispatchAsync(IDomainEvent domainEvent, CancellationToken ct);
}

/// <summary>
/// Розсилає подію конкретного типу. Обробники отримує через конструктор
/// (контейнер сам підставляє IEnumerable&lt;IEventHandler&lt;TEvent&gt;&gt;), без рефлексії.
/// </summary>
internal sealed class EventDispatcher<TEvent>(
    IEnumerable<IEventHandler<TEvent>> handlers,
    ILogger<InProcessEventBus> logger) : IEventDispatcher
    where TEvent : IDomainEvent
{
    public async Task DispatchAsync(IDomainEvent domainEvent, CancellationToken ct)
    {
        var list = handlers.ToList();
        logger.LogInformation("Подія {Event}: обробників {Count}", typeof(TEvent).Name, list.Count);

        foreach (var handler in list)
        {
            try
            {
                await handler.HandleAsync((TEvent)domainEvent, ct);
                logger.LogInformation("  ✓ {Handler}", handler.GetType().Name);
            }
            catch (Exception ex)
            {
                // Збій одного споживача не повинен ламати ініціатора та інших споживачів
                logger.LogError(ex, "  ✗ {Handler} не обробив подію {Event}", handler.GetType().Name, typeof(TEvent).Name);
            }
        }
    }
}
