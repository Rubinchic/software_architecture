using Library.Application.Catalog;
using Library.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence.Repositories;

/// <summary>Репозиторій лише формує запити. Бізнес-правил і збереження тут немає.</summary>
internal sealed class EfBookRepository(LibraryDbContext db) : IBookRepository
{
    public Task<Book?> GetByIdAsync(BookId id, CancellationToken ct = default) =>
        db.Set<Book>().FirstOrDefaultAsync(b => b.Id == id, ct);

    public Task<bool> ExistsWithIsbnAsync(Isbn isbn, CancellationToken ct = default) =>
        db.Set<Book>().AnyAsync(b => b.Isbn == isbn, ct);

    public async Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default) =>
        await db.Set<Book>().AsNoTracking().OrderBy(b => b.Title).ToListAsync(ct);

    public void Add(Book book) => db.Set<Book>().Add(book);
}
