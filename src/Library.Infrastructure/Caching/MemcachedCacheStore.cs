using System.Text.Json;
using Enyim.Caching;
using Library.Application.Common.Caching;
using Microsoft.Extensions.Logging;

namespace Library.Infrastructure.Caching;

/// <summary>
/// Адаптер порту ICacheStore до Memcached (EnyimMemcachedCore).
/// Значення зберігаються як JSON-рядок: формат не залежить від .NET-типів і його видно в telnet/nc.
/// Будь-яка помилка кешу - це лише «промах»: застосунок продовжує працювати з БД.
/// </summary>
internal sealed class MemcachedCacheStore(IMemcachedClient client, ILogger<MemcachedCacheStore> logger) : ICacheStore
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default) where T : class
    {
        try
        {
            var result = await client.GetAsync<string>(key);
            return result.Success && result.Value is { } json ? JsonSerializer.Deserialize<T>(json, Json) : null;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Memcached недоступний (get {Key}), працюю без кешу", key);
            return null;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct = default) where T : class
    {
        try
        {
            if (!await client.SetAsync(key, JsonSerializer.Serialize(value, Json), (int)ttl.TotalSeconds))
                logger.LogWarning("Memcached: не вдалося записати {Key}", key);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Memcached недоступний (set {Key})", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        try
        {
            await client.RemoveAsync(key);
        }
        catch (Exception ex)
        {
            // Видалення не вдалося - запис залишиться до кінця TTL. Це і є межа застарілості даних
            logger.LogWarning(ex, "Memcached недоступний (remove {Key}), запис зникне після TTL", key);
        }
    }
}
