using Library.Domain.SharedKernel;

namespace Library.Domain.Lending;

// Події контексту Lending: фіксують факт, що вже відбувся (назва в минулому часі),
// і несуть лише мінімально потрібні дані. Бізнес-логіки в подіях немає.

public sealed record ReaderRegisteredEvent(ReaderId ReaderId, DateTime OccurredAt) : IDomainEvent;

public sealed record BookLoanedEvent(LoanId LoanId, ReaderId ReaderId, Guid BookId, DateOnly DueOn, DateTime OccurredAt)
    : IDomainEvent;

public sealed record BookReturnedEvent(LoanId LoanId, ReaderId ReaderId, Guid BookId, Money Fine, DateTime OccurredAt)
    : IDomainEvent;
