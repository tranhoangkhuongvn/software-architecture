using nShop.Core;
using nShop.Core.SeedWork;
using StackExchange.Redis;
using System.Text.Json;
using static nShop.Core.SeedWork.ISnapshotRepository;

namespace nShop.Infrastructure.EventSnapshot.Redis;
public class RedisSnapshotRepository : ISnapshotRepository
{
    private IConnectionMultiplexer connectionMultiplexer;
    private readonly IStreamNameMapper streamNameMapper;
    private readonly IDatabase db;

    public RedisSnapshotRepository(IConnectionMultiplexer connectionMultiplexer, IStreamNameMapper streamNameMapper)
    {
        this.connectionMultiplexer = connectionMultiplexer;
        this.streamNameMapper = streamNameMapper;

        this.db = connectionMultiplexer.GetDatabase();
    }

    public Task<bool> AddSnapshotAsync<T>(Guid id, T aggregate, ulong version, CancellationToken cancellationToken) where T : class, IAggregate
    {
        var key = $"snapshot:{streamNameMapper.Map(id)}";
        var value = new Snapshot<T>
        {
            Id = id,
            Version = version,
            Value = aggregate
        };

        return db.StringSetAsync(key, JsonSerializer.Serialize(value));
    }

    public async Task<Snapshot<T>?> GetSnapshotAsync<T>(Guid id, CancellationToken cancellationToken) where T : class, IAggregate
    {
        var key = $"snapshot:{streamNameMapper.Map(id)}";
        var value = await db.StringGetAsync(key);
        
        if (value.IsNullOrEmpty)
        {
            return null;
        }

        return JsonSerializer.Deserialize<Snapshot<T>>(value!);
    }
}
