using Library.Application.Events;
using Library.Domain.SharedKernel;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure.Events;

/// <summary>
/// Шина подій у межах процесу. Єдине місце, де використовується IServiceProvider:
/// тип події відомий лише під час виконання, тому диспетчер для нього береться з контейнера.
/// Бізнес-логіка про контейнер нічого не знає.
/// </summary>
public sealed class InProcessEventBus(IServiceProvider provider) : IEventBus
{
    public Task PublishAsync(IDomainEvent domainEvent, CancellationToken ct = default)
    {
        var dispatcherType = typeof(EventDispatcher<>).MakeGenericType(domainEvent.GetType());
        var dispatcher = (IEventDispatcher)provider.GetRequiredService(dispatcherType);
        return dispatcher.DispatchAsync(domainEvent, ct);
    }
}
