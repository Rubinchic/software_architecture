using Library.Application.Lending;
using Library.Domain.Lending;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence.Repositories;

internal sealed class EfLoanRepository(LibraryDbContext db) : ILoanRepository
{
    public Task<Loan?> GetByIdAsync(LoanId id, CancellationToken ct = default) =>
        db.Set<Loan>().FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<Loan>> GetActiveByReaderAsync(ReaderId readerId, CancellationToken ct = default) =>
        await db.Set<Loan>().Where(l => l.ReaderId == readerId && l.ReturnedOn == null).ToListAsync(ct);

    public void Add(Loan loan) => db.Set<Loan>().Add(loan);
}
