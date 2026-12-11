using Library.Domain.Lending;
using Library.Domain.Lending.Fines;
using Library.Domain.SharedKernel;

namespace Library.Domain.Tests;

public class LendingTests
{
    private static readonly DateTime Now = new(2026, 11, 1, 10, 0, 0);
    private static readonly DateOnly Today = DateOnly.FromDateTime(Now);
    private readonly LoanIssuingService _service = new(TestPolicies.Lending);
    private readonly Reader _reader = Reader.Register("Іван Петренко", Email.Create("ivan@example.com"), Now);

    [Fact]
    public void Loan_is_issued_for_fourteen_days()
    {
        var loan = _service.Issue(_reader, [], Guid.NewGuid(), Now);

        Assert.Equal(Today.AddDays(14), loan.DueOn);
        Assert.Single(loan.DomainEvents.OfType<BookLoanedEvent>());
    }

    [Fact]
    public void Reader_cannot_exceed_active_loans_limit()
    {
        var loans = Enumerable.Range(0, 3)
            .Select(_ => _service.Issue(_reader, [], Guid.NewGuid(), Now))
            .ToList();

        Assert.Throws<DomainException>(() => _service.Issue(_reader, loans, Guid.NewGuid(), Now));
    }

    [Fact]
    public void Reader_with_overdue_book_cannot_borrow()
    {
        var old = _service.Issue(_reader, [], Guid.NewGuid(), Now);

        var ex = Assert.Throws<DomainException>(
            () => _service.Issue(_reader, [old], Guid.NewGuid(), Now.AddDays(20)));
        Assert.Contains("прострочені", ex.Message);
    }

    [Fact]
    public void Fine_is_charged_for_each_overdue_day()
    {
        var loan = _service.Issue(_reader, [], Guid.NewGuid(), Now);

        loan.Return(Now.AddDays(17), TestPolicies.DailyFine); // 3 дні прострочки

        Assert.Equal(15m, loan.Fine.Amount);
        Assert.False(loan.IsActive);
    }
}
