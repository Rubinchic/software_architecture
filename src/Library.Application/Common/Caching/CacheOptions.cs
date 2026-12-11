using System.ComponentModel.DataAnnotations;

namespace Library.Application.Common.Caching;

/// <summary>Час життя записів кешу (TTL) з конфігурації, секція "Cache".</summary>
public sealed class CacheOptions
{
    public const string SectionName = "Cache";

    /// <summary>Картка книги: змінюється лише при видачі/поверненні та додаванні примірників.</summary>
    [Range(1, 3600)]
    public int BookTtlSeconds { get; init; } = 60;

    /// <summary>Список каталогу: змінюється частіше (будь-яка книга), тому TTL коротший.</summary>
    [Range(1, 3600)]
    public int BookListTtlSeconds { get; init; } = 30;
}
