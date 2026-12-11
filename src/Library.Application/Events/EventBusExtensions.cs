using Library.Domain.SharedKernel;

namespace Library.Application.Events;

public static class EventBusExtensions
{
    /// <summary>Публікує події, накопичені агрегатом, і очищує їх список.</summary>
    public static async Task PublishDomainEventsAsync<TId>(
        this IEventBus bus, AggregateRoot<TId> aggregate, CancellationToken ct = default)
        where TId : notnull
    {
        var events = aggregate.DomainEvents.ToList();
        aggregate.ClearDomainEvents();

        foreach (var domainEvent in events)
            await bus.PublishAsync(domainEvent, ct);
    }
}
