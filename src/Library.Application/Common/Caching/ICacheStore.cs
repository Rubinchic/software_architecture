namespace Library.Application.Common.Caching;

/// <summary>
/// Порт кешу. Прикладний шар не знає, де зберігаються дані (Memcached, пам'ять процесу тощо).
/// Реалізація не повинна кидати винятків через недоступність кешу: у такому разі
/// GetAsync повертає «немає в кеші», і дані читаються з основного джерела.
/// </summary>
public interface ICacheStore
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class;
    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default) where T : class;
    Task RemoveAsync(string key, CancellationToken ct = default);
}
