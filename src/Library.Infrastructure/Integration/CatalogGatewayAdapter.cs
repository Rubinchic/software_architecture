using Library.Application.Catalog.Contracts;
using Library.Application.Lending.Ports;

namespace Library.Infrastructure.Integration;

/// <summary>
/// Anti-Corruption Layer між контекстами: перекладає контракт Catalog (ICatalogApi)
/// у модель, якою оперує контекст Lending (ICatalogGateway).
/// </summary>
public sealed class CatalogGatewayAdapter(ICatalogApi catalogApi) : ICatalogGateway
{
    public async Task<LendableBook?> GetLendableBookAsync(Guid bookId, CancellationToken ct = default)
    {
        var info = await catalogApi.FindBookAsync(bookId, ct);
        return info is null
            ? null
            : new LendableBook(info.BookId, $"{info.Author} — «{info.Title}»", info.AvailableCopies > 0);
    }

    public Task<bool> ReserveCopyAsync(Guid bookId, CancellationToken ct = default) =>
        catalogApi.TryReserveCopyAsync(bookId, ct);

    public Task ReturnCopyAsync(Guid bookId, CancellationToken ct = default) =>
        catalogApi.ReleaseCopyAsync(bookId, ct);
}
