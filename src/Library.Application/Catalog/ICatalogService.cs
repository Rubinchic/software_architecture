namespace Library.Application.Catalog;

/// <summary>Сценарії керування каталогом (для бібліотекаря).</summary>
public interface ICatalogService
{
    Task<BookDetailsDto> AddBookAsync(AddBookCommand cmd, CancellationToken ct = default);
    Task<IReadOnlyList<BookSummaryDto>> GetBooksAsync(CancellationToken ct = default);
    Task<BookDetailsDto> GetBookAsync(Guid id, CancellationToken ct = default);
    Task<BookDetailsDto> AddCopiesAsync(Guid id, int count, CancellationToken ct = default);
}
