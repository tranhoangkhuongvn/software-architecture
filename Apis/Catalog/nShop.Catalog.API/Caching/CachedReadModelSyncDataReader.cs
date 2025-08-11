namespace nShop.Catalog.API.Caching
{
    public class CachedReadModelSyncDataReader<T> : IReadModelSyncDataReader<T> where T : class, IDto
    {
        private readonly IReadModelSyncDataReader<T> parent;
        private readonly IDistributedCache cache;
        private readonly ILogger<CachedReadModelSyncDataReader<T>> logger;
        private readonly string KeyPrefix = $"{Consts.CachePrefix}{typeof(T).FullName}";
        private readonly Func<string, Type, bool, TimeSpan> fTimeOut;

        public CachedReadModelSyncDataReader(
            IReadModelSyncDataReader<T> parent, 
            IDistributedCache cache, 
            ILogger<CachedReadModelSyncDataReader<T>> logger, 
            Func<string, Type, bool, TimeSpan>? fTimeOut = null)
        {
            this.parent = parent;
            this.cache = cache;
            this.logger = logger;

            this.fTimeOut = fTimeOut ?? this.GetDefaultTimeOut;
        }

        public async Task<T?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            // TODO: requires some lock merchanism to avoid cache stampede

            var key = $"{KeyPrefix}:{id}";
            var bytesValue = await cache.GetAsync(key, cancellationToken);

            if (bytesValue != null)
            {
                if (logger.IsEnabled(LogLevel.Debug))
                    logger.LogDebug("Cache hit '{key}'", key);
                return CachedReadModelSyncDataReader<T>.Deserialize(bytesValue);
            }

            if (logger.IsEnabled(LogLevel.Debug))
                logger.LogDebug("Cache miss '{key}'", key);
            var result = await parent.FindByIdAsync(id, cancellationToken);

            if (result != null)
            {
                bytesValue = CachedReadModelSyncDataReader<T>.Serialize(result);
                await cache.SetAsync(key, bytesValue, new DistributedCacheEntryOptions()
                {
                    SlidingExpiration = GetDefaultTimeOut("FindByIdAsync", typeof(T), true)
                }, cancellationToken);
            }
            else // not found
            {
                await cache.SetAsync(key, [], cancellationToken);
            }


            return result;
        }
        private static byte[] Serialize(T? result)
        {
            if (result == null)
                return []; 

            return System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(result);
        }

        private static T? Deserialize(byte[] bytesValue)
        {
            if (bytesValue.Length == 0) // deleted
                return null;

            return System.Text.Json.JsonSerializer.Deserialize<T>(bytesValue);
        }
        private TimeSpan GetDefaultTimeOut(string funcName, Type entityType, bool isFound)
        {
            if (!isFound)
                return TimeSpan.FromSeconds(3);

            switch (funcName)
            {
                case nameof(FindByIdAsync):
                    return TimeSpan.FromSeconds(60);
                default:
                    return TimeSpan.FromSeconds(60);
            }
        }
    }
}
