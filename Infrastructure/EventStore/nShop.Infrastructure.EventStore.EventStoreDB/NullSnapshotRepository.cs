using nShop.Core.SeedWork;

namespace nShop.Infrastructure.EventStore.EventStoreDB
{
    internal class NullSnapshotRepository : ISnapshotRepository
    {
        Task<bool> ISnapshotRepository.AddSnapshotAsync<T>(Guid id, T aggregate, ulong version, CancellationToken cancellationToken)
        {
            return Task.FromResult(false);
        }

        Task<ISnapshotRepository.Snapshot<T>?> ISnapshotRepository.GetSnapshotAsync<T>(Guid id, CancellationToken cancellationToken)
        {
            return Task.FromResult<ISnapshotRepository.Snapshot<T>?>(null);
        }
    }
}