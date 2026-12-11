namespace Library.Application.Lending.Ports;

/// <summary>
/// Порт контексту Lending: те, що йому потрібно від каталогу, описане його власною мовою.
/// Реалізується адаптером в Infrastructure (Anti-Corruption Layer).
/// </summary>
public interface ICatalogGateway
{
    Task<LendableBook?> GetLendableBookAsync(Guid bookId, CancellationToken ct = default);
    Task<bool> ReserveCopyAsync(Guid bookId, CancellationToken ct = default);
    Task ReturnCopyAsync(Guid bookId, CancellationToken ct = default);
}

public sealed record LendableBook(Guid BookId, string DisplayName, bool HasFreeCopies);
