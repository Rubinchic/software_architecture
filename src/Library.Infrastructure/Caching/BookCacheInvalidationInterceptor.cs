using Library.Application.Catalog;
using Library.Application.Common.Caching;
using Library.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Library.Infrastructure.Caching;

/// <summary>
/// Інвалідація кешу каталогу після зміни книг.
/// Перед збереженням запам'ятовує, які книги додано або змінено, а ПІСЛЯ успішного коміту
/// видаляє їхні записи та список каталогу. Так кеш очищається для всіх сценаріїв - додавання
/// примірників, видачі, повернення - і бізнес-логіці не потрібно про нього знати.
/// </summary>
internal sealed class BookCacheInvalidationInterceptor(ICacheStore cache, ILogger<BookCacheInvalidationInterceptor> logger)
    : SaveChangesInterceptor
{
    private readonly List<Guid> _changedBooks = [];

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        _changedBooks.Clear();
        if (eventData.Context is { } db)
        {
            _changedBooks.AddRange(db.ChangeTracker.Entries<Book>()
                .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                .Select(e => e.Entity.Id.Value));
        }
        return ValueTask.FromResult(result);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken ct = default)
    {
        if (_changedBooks.Count > 0)
        {
            foreach (var id in _changedBooks)
                await cache.RemoveAsync(CatalogCacheKeys.Book(id), ct);
            await cache.RemoveAsync(CatalogCacheKeys.BookList, ct);
            logger.LogInformation("Кеш: інвалідація після збереження, змінено книг: {Count}", _changedBooks.Count);
            _changedBooks.Clear();
        }
        return result;
    }

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken ct = default)
    {
        // Транзакцію відкочено - дані в БД не змінились, кеш залишається коректним
        _changedBooks.Clear();
        return Task.CompletedTask;
    }
}
