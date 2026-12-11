namespace Library.Domain.SharedKernel;

public interface IDomainEvent
{
    DateTime OccurredAt { get; }
}
