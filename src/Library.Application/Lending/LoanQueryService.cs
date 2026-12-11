using Library.Application.Common;
using Library.Application.Lending.Ports;
using Library.Domain.Lending;

namespace Library.Application.Lending;

/// <summary>Одна відповідальність: читання даних про видачі (нічого не змінює).</summary>
public sealed class LoanQueryService(ILoanRepository loans, ICatalogGateway catalog, IClock clock) : ILoanQueryService
{
    public async Task<IReadOnlyList<ActiveLoanDto>> GetActiveLoansAsync(Guid readerId, CancellationToken ct = default)
    {
        var result = new List<ActiveLoanDto>();
        foreach (var loan in await loans.GetActiveByReaderAsync(new ReaderId(readerId), ct))
        {
            var book = await catalog.GetLendableBookAsync(loan.BookId, ct);
            result.Add(loan.ToActiveDto(book?.DisplayName ?? "—", clock.Today));
        }
        return result;
    }
}
