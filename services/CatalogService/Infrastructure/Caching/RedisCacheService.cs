using System.Text.Json;
using StackExchange.Redis;

namespace CatalogService.Infrastructure.Caching;

public class RedisCacheService(IConnectionMultiplexer redis)
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<T?> GetAsync<T>(string key)
    {
        var value = await _db.StringGetAsync(key);
        return value.HasValue ? JsonSerializer.Deserialize<T>(value!) : default;
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null) =>
        _db.StringSetAsync(key, JsonSerializer.Serialize(value), expiry ?? TimeSpan.FromMinutes(5));

    public Task RemoveAsync(string key) => _db.KeyDeleteAsync(key);

    public Task RemoveManyAsync(params string[] keys) =>
        Task.WhenAll(keys.Select(k => _db.KeyDeleteAsync(k)));
}
