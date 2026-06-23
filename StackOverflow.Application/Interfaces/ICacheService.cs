

namespace StackOverflow.StackOverflow.Application.Interfaces;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key);
    Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
    Task<long> IncrementAsync(string key);
    Task RemoveAsync(string key);
}
