namespace Library.Application.Lending;

public interface ILoanQueryService
{
    Task<IReadOnlyList<ActiveLoanDto>> GetActiveLoansAsync(Guid readerId, CancellationToken ct = default);
}
