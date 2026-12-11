namespace Library.Application.Catalog;

/// <summary>
/// Ключі кешу каталогу в одному місці: їх використовують і читання, і інвалідація.
/// Префікс з версією дозволяє «скинути» весь кеш, якщо зміниться формат DTO.
/// </summary>
public static class CatalogCacheKeys
{
    private const string Prefix = "library:v1:catalog";

    public static string Book(Guid id) => $"{Prefix}:book:{id:N}";
    public static string BookList => $"{Prefix}:books";
}
