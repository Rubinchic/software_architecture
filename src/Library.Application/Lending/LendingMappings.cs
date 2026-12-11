using Library.Domain.Lending;

namespace Library.Application.Lending;

/// <summary>Мапінг доменної моделі Lending у DTO окремих сценаріїв.</summary>
internal static class LendingMappings
{
    public static ReaderRegisteredDto ToRegisteredDto(this Reader reader) =>
        new(reader.Id.Value, reader.FullName, reader.Email.Value);

    public static LoanIssuedDto ToIssuedDto(this Loan loan, string book) =>
        new(loan.Id.Value, book, loan.IssuedOn, loan.DueOn);

    public static LoanReturnedDto ToReturnedDto(this Loan loan, string book)
    {
        var returnedOn = loan.ReturnedOn
                         ?? throw new InvalidOperationException("Видачу ще не повернуто.");
        var daysOverdue = Math.Max(0, returnedOn.DayNumber - loan.DueOn.DayNumber);
        return new LoanReturnedDto(loan.Id.Value, book, returnedOn, daysOverdue, loan.Fine.Amount);
    }

    public static ActiveLoanDto ToActiveDto(this Loan loan, string book, DateOnly today) =>
        new(loan.Id.Value, book, loan.IssuedOn, loan.DueOn, loan.IsOverdue(today));
}
