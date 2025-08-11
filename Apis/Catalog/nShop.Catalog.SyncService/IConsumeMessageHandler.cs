namespace nShop.Catalog.SyncService
{
    internal interface IConsumeMessageHandler
    {
        Task Handle(ConsumeResult<string, string> result);
    }
}
