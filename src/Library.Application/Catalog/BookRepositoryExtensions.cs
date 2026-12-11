using Library.Application.Common;
using Library.Domain.Catalog;

namespace Library.Application.Catalog;

internal static class BookRepositoryExtensions
{
    public static async Task<Book> GetRequiredAsync(this IBookRepository books, Guid id, CancellationToken ct) =>
        await books.GetByIdAsync(new BookId(id), ct) ?? throw new NotFoundException("Книгу", id);
}
