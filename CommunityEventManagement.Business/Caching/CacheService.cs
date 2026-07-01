using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Business.Caching;

/// <summary>In-memory cache service interface.</summary>
public interface ICacheService
{
    T? Get<T>(string key);
    void Set<T>(string key, T value, TimeSpan? expiration = null);
    void Remove(string key);
    void Clear();
}

/// <summary>
/// In-memory cache service implementation implementing the Singleton pattern via DI.
/// Provides typed Get/Set/Remove operations with automatic expiration.
/// </summary>
public class CacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CacheService> _logger;
    private readonly HashSet<string> _keys = [];
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromMinutes(5);

    public CacheService(IMemoryCache cache, ILogger<CacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public T? Get<T>(string key)
    {
        if (_cache.TryGetValue(key, out T? value))
        {
            _logger.LogDebug("Cache hit: {Key}", key);
            return value;
        }
        _logger.LogDebug("Cache miss: {Key}", key);
        return default;
    }

    public void Set<T>(string key, T value, TimeSpan? expiration = null)
    {
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration ?? DefaultExpiration
        };
        _cache.Set(key, value, options);
        _keys.Add(key);
    }

    public void Remove(string key)
    {
        _cache.Remove(key);
        _keys.Remove(key);
    }

    public void Clear()
    {
        foreach (var key in _keys) _cache.Remove(key);
        _keys.Clear();
        _logger.LogInformation("Cache cleared.");
    }
}
