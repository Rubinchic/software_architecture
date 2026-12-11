using Library.Domain.Catalog;

namespace Library.Application.Catalog;

/// <summary>
/// Мапінг доменної моделі Catalog у DTO. Знаходиться в прикладному шарі:
/// DTO не знають про домен, а домен - про DTO.
/// </summary>
internal static class CatalogMappings
{
    public static BookSummaryDto ToSummary(this Book book) =>
        new(book.Id.Value, book.Title, book.Author, book.AvailableCopies);

    public static BookDetailsDto ToDetails(this Book book) =>
        new(book.Id.Value, book.Isbn.Value, book.Title, book.Author,
            book.PublicationYear, book.TotalCopies, book.AvailableCopies);
}
