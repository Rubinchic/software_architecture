using Library.Domain.Lending.Fines;
using Library.Domain.SharedKernel;

namespace Library.Domain.Lending;

/// <summary>Агрегат контексту Lending: видача книги читачу.</summary>
public sealed class Loan : AggregateRoot<LoanId>
{
    public ReaderId ReaderId { get; private set; }

    /// <summary>Посилання на книгу з контексту Catalog лише за ідентифікатором.</summary>
    public Guid BookId { get; private set; }

    public DateOnly IssuedOn { get; private set; }
    public DateOnly DueOn { get; private set; }
    public DateOnly? ReturnedOn { get; private set; }
    public Money Fine { get; private set; } = Money.Zero;

    public bool IsActive => ReturnedOn is null;

    private Loan(LoanId id, ReaderId readerId, Guid bookId, DateOnly issuedOn, DateOnly dueOn)
    {
        Id = id;
        ReaderId = readerId;
        BookId = bookId;
        IssuedOn = issuedOn;
        DueOn = dueOn;
    }

    internal static Loan Issue(ReaderId readerId, Guid bookId, DateTime now, LendingPolicy policy)
    {
        var today = DateOnly.FromDateTime(now);
        var loan = new Loan(LoanId.New(), readerId, bookId, today, today.AddDays(policy.LoanPeriodDays));
        loan.Raise(new BookLoanedEvent(loan.Id, readerId, bookId, loan.DueOn, now));
        return loan;
    }

    public bool IsOverdue(DateOnly today) => IsActive && today > DueOn;

    public void Return(DateTime now, IFinePolicy finePolicy)
    {
        var today = DateOnly.FromDateTime(now);
        if (!IsActive)
            throw new DomainException("Книгу за цією видачею вже повернуто.");
        if (today < IssuedOn)
            throw new DomainException("Дата повернення не може бути раніше дати видачі.");

        // Як рахувати штраф - вирішує стратегія; Loan лише фіксує результат
        Fine = finePolicy.Calculate(DueOn, today);
        ReturnedOn = today;

        Raise(new BookReturnedEvent(Id, ReaderId, BookId, Fine, now));
    }
}
