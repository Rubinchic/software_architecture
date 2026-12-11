using Library.Domain.SharedKernel;

namespace Library.Application.Events;

/// <summary>
/// Шина подій. Ініціатор (producer) лише публікує факт і не знає,
/// які компоненти (consumers) на нього відреагують.
/// </summary>
public interface IEventBus
{
    Task PublishAsync(IDomainEvent domainEvent, CancellationToken ct = default);
}
