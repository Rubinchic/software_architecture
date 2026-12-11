using Library.Application.Catalog;
using Library.Application.Lending;
using Library.Domain.Catalog;
using Library.Domain.Lending;
using Library.Domain.Lending.Fines;

namespace Library.Application.Tests;

public class MappingTests
{
    private static readonly DateTime Now = new(2026, 11, 1, 10, 0, 0);
    private static readonly LendingPolicy Policy = new(MaxActiveLoans: 3, LoanPeriodDays: 14);
    private static readonly IFinePolicy Fine = new DailyFinePolicy(Money.Uah(5m));

    private static Loan IssueLoan()
    {
        var reader = Reader.Register("Іван Петренко", Email.Create("ivan@example.com"), Now);
        return new LoanIssuingService(Policy).Issue(reader, [], Guid.NewGuid(), Now);
    }

    [Fact]
    public void Book_is_mapped_to_summary_and_details()
    {
        var book = Book.Create(Isbn.Create("978-0-13-235088-4"), "Clean Code", "R. Martin", 2008, 3, Now);
        book.TakeCopy();

        var summary = book.ToSummary();
        var details = book.ToDetails();

        Assert.Equal(new BookSummaryDto(book.Id.Value, "Clean Code", "R. Martin", 2), summary);
        Assert.Equal(new BookDetailsDto(book.Id.Value, "9780132350884", "Clean Code", "R. Martin", 2008, 3, 2), details);
    }

    [Fact]
    public void Returned_loan_dto_contains_days_overdue_and_fine()
    {
        var loan = IssueLoan();
        loan.Return(Now.AddDays(17), Fine); // 3 дні прострочки

        var dto = loan.ToReturnedDto("R. Martin — «Clean Code»");

        Assert.Equal(new DateOnly(2026, 11, 18), dto.ReturnedOn);
        Assert.Equal(3, dto.DaysOverdue);
        Assert.Equal(15m, dto.Fine);
    }

    [Fact]
    public void Active_loan_dto_shows_overdue_flag()
    {
        var loan = IssueLoan();

        Assert.False(loan.ToActiveDto("book", new DateOnly(2026, 11, 15)).IsOverdue);
        Assert.True(loan.ToActiveDto("book", new DateOnly(2026, 11, 16)).IsOverdue);
    }

    [Fact]
    public void Not_returned_loan_cannot_be_mapped_as_returned()
    {
        Assert.Throws<InvalidOperationException>(() => IssueLoan().ToReturnedDto("book"));
    }
}
