namespace Library.Application.Catalog.Contracts;

/// <summary>
/// Опублікований контракт контексту Catalog (Open Host Service).
/// Лише через нього інші bounded context можуть звертатися до каталогу.
/// </summary>
public interface ICatalogApi
{
    Task<CatalogBookInfo?> FindBookAsync(Guid bookId, CancellationToken ct = default);
    Task<bool> TryReserveCopyAsync(Guid bookId, CancellationToken ct = default);
    Task ReleaseCopyAsync(Guid bookId, CancellationToken ct = default);
}

public sealed record CatalogBookInfo(Guid BookId, string Title, string Author, int AvailableCopies);
