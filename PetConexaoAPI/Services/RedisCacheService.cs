using StackExchange.Redis;
using System.Text.Json;
<<<<<<< HEAD
using Microsoft.Extensions.Caching.Memory;
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab

namespace PetConexaoAPI.Services
{
    public interface ICacheService
    {
        Task<T?> GetAsync<T>(string key);
        Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
        Task RemoveAsync(string key);
        Task<bool> ExistsAsync(string key);
        Task RemoveByPatternAsync(string pattern);
    }

    public class RedisCacheService : ICacheService
    {
        private readonly IConnectionMultiplexer _connectionMultiplexer;
        private readonly IDatabase _db;
        private readonly ILogger<RedisCacheService> _logger;

        public RedisCacheService(IConnectionMultiplexer connectionMultiplexer, ILogger<RedisCacheService> logger)
        {
            _connectionMultiplexer = connectionMultiplexer;
            _db = connectionMultiplexer.GetDatabase();
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                var value = await _db.StringGetAsync(key);
                if (value.IsNullOrEmpty) return default;

                return JsonSerializer.Deserialize<T>(value.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter cache: {Key}", key);
                return default;
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            try
            {
                var json = JsonSerializer.Serialize(value);
                await _db.StringSetAsync(key, json, expiry);
                _logger.LogInformation("Cache salvo: {Key}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar cache: {Key}", key);
            }
        }

        public async Task RemoveAsync(string key)
        {
            try
            {
                await _db.KeyDeleteAsync(key);
                _logger.LogInformation("Cache removido: {Key}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover cache: {Key}", key);
            }
        }

        public async Task<bool> ExistsAsync(string key)
        {
            try
            {
                return await _db.KeyExistsAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar cache: {Key}", key);
                return false;
            }
        }

        public async Task RemoveByPatternAsync(string pattern)
        {
            try
            {
                var server = _connectionMultiplexer.GetServer(_connectionMultiplexer.GetEndPoints().First());
                var keys = server.Keys(pattern: pattern);
                
                foreach (var key in keys)
                {
                    await _db.KeyDeleteAsync(key);
                }
                
                _logger.LogInformation("Cache padrão removido: {Pattern}", pattern);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover cache por padrão: {Pattern}", pattern);
            }
        }
    }
<<<<<<< HEAD

    public class InMemoryCacheService : ICacheService
    {
        private readonly Microsoft.Extensions.Caching.Memory.IMemoryCache _memoryCache;
        private readonly ILogger<InMemoryCacheService> _logger;
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> _keys = new();

        public InMemoryCacheService(Microsoft.Extensions.Caching.Memory.IMemoryCache memoryCache, ILogger<InMemoryCacheService> logger)
        {
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public Task<T?> GetAsync<T>(string key)
        {
            if (_memoryCache.TryGetValue(key, out object? rawValue) && rawValue is T value)
            {
                return Task.FromResult<T?>(value);
            }
            return Task.FromResult<T?>(default);
        }

        public Task SetAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            var options = new MemoryCacheEntryOptions();
            if (expiry.HasValue)
            {
                options.AbsoluteExpirationRelativeToNow = expiry.Value;
            }
            _memoryCache.Set(key, value, options);
            _keys.TryAdd(key, true);
            _logger.LogInformation("Cache local em memória salvo: {Key}", key);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(string key)
        {
            _memoryCache.Remove(key);
            _keys.TryRemove(key, out _);
            _logger.LogInformation("Cache local em memória removido: {Key}", key);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string key)
        {
            var exists = _memoryCache.TryGetValue(key, out _);
            return Task.FromResult(exists);
        }

        public Task RemoveByPatternAsync(string pattern)
        {
            var regexPattern = "^" + System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\*", ".*") + "$";
            var regex = new System.Text.RegularExpressions.Regex(regexPattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            foreach (var key in _keys.Keys)
            {
                if (regex.IsMatch(key))
                {
                    _memoryCache.Remove(key);
                    _keys.TryRemove(key, out _);
                }
            }
            _logger.LogInformation("Cache local em memória removido por padrão: {Pattern}", pattern);
            return Task.CompletedTask;
        }
    }
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
}
