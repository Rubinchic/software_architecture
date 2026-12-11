using Library.Application.Common;
using Library.Application.Events;
using Library.Domain.Catalog;

namespace Library.Application.Catalog;

/// <summary>Керування каталогом. Працює лише з абстракціями IBookRepository та IUnitOfWork.</summary>
public sealed class CatalogService(IBookRepository books, IUnitOfWork unitOfWork, IEventBus events, IClock clock)
    : ICatalogService
{
    public async Task<BookDetailsDto> AddBookAsync(AddBookCommand cmd, CancellationToken ct = default)
    {
        // Формат і унікальність ISBN уже перевірив AddBookCommandValidator
        var book = Book.Create(Isbn.Create(cmd.Isbn), cmd.Title, cmd.Author, cmd.Year, cmd.Copies, clock.Now);
        books.Add(book);
        await unitOfWork.SaveChangesAsync(ct);

        // Події публікуються лише після успішного збереження
        await events.PublishDomainEventsAsync(book, ct);
        return book.ToDetails();
    }

    public async Task<IReadOnlyList<BookSummaryDto>> GetBooksAsync(CancellationToken ct = default) =>
        (await books.GetAllAsync(ct)).Select(b => b.ToSummary()).ToList();

    public async Task<BookDetailsDto> GetBookAsync(Guid id, CancellationToken ct = default) =>
        (await books.GetRequiredAsync(id, ct)).ToDetails();

    public async Task<BookDetailsDto> AddCopiesAsync(Guid id, int count, CancellationToken ct = default)
    {
        var book = await books.GetRequiredAsync(id, ct);
        book.AddCopies(count);
        await unitOfWork.SaveChangesAsync(ct);
        return book.ToDetails();
    }
}
