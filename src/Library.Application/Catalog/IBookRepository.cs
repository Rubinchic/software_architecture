using Library.Domain.Catalog;

namespace Library.Application.Catalog;

/// <summary>
/// Колекція книг каталогу. Репозиторій лише знаходить і додає агрегати -
/// зміни зберігає IUnitOfWork, тому методів Update/Save тут немає.
/// </summary>
public interface IBookRepository
{
    Task<Book?> GetByIdAsync(BookId id, CancellationToken ct = default);
    Task<bool> ExistsWithIsbnAsync(Isbn isbn, CancellationToken ct = default);
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default);
    void Add(Book book);
}
