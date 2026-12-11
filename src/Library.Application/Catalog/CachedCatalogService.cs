using Library.Application.Common.Caching;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Library.Application.Catalog;

/// <summary>
/// Декоратор над CatalogService: додає кешування до операцій читання (cache-aside),
/// не змінюючи бізнес-логіки. Операції запису делегуються без змін, а кеш для змінених
/// книг очищається після збереження в БД (див. BookCacheInvalidationInterceptor).
/// </summary>
public sealed class CachedCatalogService(
    ICatalogService inner, ICacheStore cache, IOptions<CacheOptions> options, ILogger<CachedCatalogService> logger)
    : ICatalogService
{
    private readonly CacheOptions _options = options.Value;

    public async Task<BookDetailsDto> GetBookAsync(Guid id, CancellationToken ct = default)
    {
        var key = CatalogCacheKeys.Book(id);

        var cached = await cache.GetAsync<BookDetailsDto>(key, ct);
        if (cached is not null)
        {
            logger.LogInformation("Кеш: HIT {Key}", key);
            return cached;
        }

        // Fallback до БД. NotFoundException пролітає далі і не кешується
        logger.LogInformation("Кеш: MISS {Key}, читаю з БД", key);
        var book = await inner.GetBookAsync(id, ct);
        await cache.SetAsync(key, book, TimeSpan.FromSeconds(_options.BookTtlSeconds), ct);
        return book;
    }

    public async Task<IReadOnlyList<BookSummaryDto>> GetBooksAsync(CancellationToken ct = default)
    {
        var key = CatalogCacheKeys.BookList;

        var cached = await cache.GetAsync<List<BookSummaryDto>>(key, ct);
        if (cached is not null)
        {
            logger.LogInformation("Кеш: HIT {Key}", key);
            return cached;
        }

        logger.LogInformation("Кеш: MISS {Key}, читаю з БД", key);
        var books = (await inner.GetBooksAsync(ct)).ToList();
        await cache.SetAsync(key, books, TimeSpan.FromSeconds(_options.BookListTtlSeconds), ct);
        return books;
    }

    // Запис - без кешування
    public Task<BookDetailsDto> AddBookAsync(AddBookCommand cmd, CancellationToken ct = default) =>
        inner.AddBookAsync(cmd, ct);

    public Task<BookDetailsDto> AddCopiesAsync(Guid id, int count, CancellationToken ct = default) =>
        inner.AddCopiesAsync(id, count, ct);
}
