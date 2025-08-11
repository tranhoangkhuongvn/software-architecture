namespace nShop.Core.SeedWork
{
    public interface IEventRepository 
    {
        Task<T?> FindAsync<T>(Guid id, ulong? version = null, bool skipSnapshot = false, CancellationToken cancellationToken = default) where T : class, IAggregate;
        Task<ulong> AddAsync<T>(Guid id, T aggregate, CancellationToken cancellationToken = default) where T : class, IAggregate;
        Task<ulong> UpdateAsync<T>(Guid id, T aggregate, ulong? expectedRevision = null, CancellationToken cancellationToken = default) where T : class, IAggregate;
        Task<ulong> DeleteAsync<T>(Guid id, T aggregate, ulong? expectedRevision = null, CancellationToken cancellationToken = default) where T : class, IAggregate;

    }

    //public interface IEventRepository<T>: IEventRepository  where T : class, IAggregate
    //{
    //    Task<T?> FindAsync(Guid id, ulong? version = null, CancellationToken cancellationToken = default);
    //    Task<ulong> AddAsync(Guid id, T aggregate, CancellationToken cancellationToken = default);
    //    Task<ulong> UpdateAsync(Guid id, T aggregate, ulong? expectedRevision = null, CancellationToken cancellationToken = default);
    //    Task<ulong> DeleteAsync(Guid id, T aggregate, ulong? expectedRevision = null, CancellationToken cancellationToken = default);

    //}
}
