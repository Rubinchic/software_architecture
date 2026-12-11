using Library.Application.Lending;
using Library.Domain.Lending;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence.Repositories;

internal sealed class EfReaderRepository(LibraryDbContext db) : IReaderRepository
{
    public Task<Reader?> GetByIdAsync(ReaderId id, CancellationToken ct = default) =>
        db.Set<Reader>().FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<bool> ExistsWithEmailAsync(Email email, CancellationToken ct = default) =>
        db.Set<Reader>().AnyAsync(r => r.Email == email, ct);

    public void Add(Reader reader) => db.Set<Reader>().Add(reader);
}
