using Library.Domain.SharedKernel;

namespace Library.Domain.Catalog;

public sealed record BookAddedToCatalogEvent(BookId BookId, int Copies, DateTime OccurredAt) : IDomainEvent;
