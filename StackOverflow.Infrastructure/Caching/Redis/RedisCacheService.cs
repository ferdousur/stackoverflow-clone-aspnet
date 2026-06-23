
using StackOverflow.StackOverflow.Application.Interfaces;
using StackExchange.Redis;
using System.Text.Json;

namespace StackOverflow.StackOverflow.Infrastructure.Caching;

public class RedisCacheService : ICacheService
{
    private readonly IDatabase _redisDb;

    public RedisCacheService(IConnectionMultiplexer redisDb)
    {
        _redisDb = redisDb.GetDatabase();
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var value = await _redisDb.StringGetAsync(key);
        if (value.IsNullOrEmpty)
        {
            return default;
        }
        return JsonSerializer.Deserialize<T>(value.ToString());
    }


    public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
    {
        var json = JsonSerializer.Serialize(value);

        await _redisDb.StringSetAsync(key, json, expiry, When.Always, CommandFlags.None);
    }
    public async Task RemoveAsync(string key)
    {
        await _redisDb.KeyDeleteAsync(key);
    }

    public async Task<long> IncrementAsync(string key)
    {
        return await _redisDb.StringIncrementAsync(key);
    }

}