using Library.Application.Common;

namespace Library.Infrastructure.Persistence;

/// <summary>
/// Unit of Work поверх EF Core. Репозиторії одного запиту працюють з тим самим (Scoped)
/// LibraryDbContext, тож усі їхні зміни потрапляють в одну транзакцію SaveChanges.
/// </summary>
internal sealed class EfUnitOfWork(LibraryDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken ct = default) =>
        await db.SaveChangesAsync(ct);
}
