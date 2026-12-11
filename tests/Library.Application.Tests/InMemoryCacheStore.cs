using System.Collections.Concurrent;
using System.Text.Json;
using Library.Application.Common.Caching;

namespace Library.Application.Tests;

/// <summary>
/// Тестова реалізація порту кешу: окремий кеш на кожен тест, без зовнішнього Memcached.
/// Значення серіалізуються, як і в Memcached, щоб тест не отримав той самий об'єкт за посиланням.
/// </summary>
public sealed class InMemoryCacheStore : ICacheStore
{
    private readonly ConcurrentDictionary<string, string> _items = new();

    public List<string> Removed { get; } = [];
    public bool Available { get; set; } = true;
    public IEnumerable<string> Keys => _items.Keys;

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class =>
        Task.FromResult(Available && _items.TryGetValue(key, out var json) ? JsonSerializer.Deserialize<T>(json) : null);

    public Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default) where T : class
    {
        if (Available) _items[key] = JsonSerializer.Serialize(value);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken ct = default)
    {
        Removed.Add(key);
        _items.TryRemove(key, out _);
        return Task.CompletedTask;
    }
}
