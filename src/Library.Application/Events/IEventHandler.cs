using Library.Domain.SharedKernel;

namespace Library.Application.Events;

/// <summary>Обробник однієї події, відповідальний за один сценарій реакції системи.</summary>
public interface IEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken ct = default);
}
