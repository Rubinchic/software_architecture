namespace Library.Application.Lending;

public interface ILoanService
{
    Task<LoanIssuedDto> IssueAsync(IssueLoanCommand cmd, CancellationToken ct = default);
    Task<LoanReturnedDto> ReturnAsync(Guid loanId, CancellationToken ct = default);
}
