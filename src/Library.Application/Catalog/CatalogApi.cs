using Library.Application.Catalog.Contracts;
using Library.Domain.Catalog;

namespace Library.Application.Catalog;

/// <summary>
/// Реалізація опублікованого контракту Catalog для інших bounded context.
/// Сам нічого не зберігає: зміни фіксує Unit of Work сценарію, який його викликав,
/// тому резервування примірника і видача зберігаються разом.
/// </summary>
public sealed class CatalogApi(IBookRepository books) : ICatalogApi
{
    public async Task<CatalogBookInfo?> FindBookAsync(Guid bookId, CancellationToken ct = default)
    {
        var book = await books.GetByIdAsync(new BookId(bookId), ct);
        return book is null ? null : new CatalogBookInfo(book.Id.Value, book.Title, book.Author, book.AvailableCopies);
    }

    public async Task<bool> TryReserveCopyAsync(Guid bookId, CancellationToken ct = default)
    {
        var book = await books.GetByIdAsync(new BookId(bookId), ct);
        if (book is null || book.AvailableCopies == 0)
            return false;

        book.TakeCopy();
        return true;
    }

    public async Task ReleaseCopyAsync(Guid bookId, CancellationToken ct = default)
    {
        var book = await books.GetRequiredAsync(bookId, ct);
        book.ReturnCopy();
    }
}
