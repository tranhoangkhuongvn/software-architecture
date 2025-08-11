namespace nShop.Core.SeedWork
{
    public interface ISnapshotRepository
    {
        Task<Snapshot<T>?> GetSnapshotAsync<T>(Guid id, CancellationToken cancellationToken = default) where T : class, IAggregate;
        Task<bool> AddSnapshotAsync<T>(Guid id, T aggregate, ulong version, CancellationToken cancellationToken = default) where T : class, IAggregate;

        public class Snapshot<T>
        {
            public Guid Id { get; set; }
            public ulong Version { get; set; }
            public T? Value { get; set; }
        }
    }
}
