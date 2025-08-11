internal class CatalogMessageHandler: IConsumeMessageHandler
{
    private readonly ILogger<CatalogMessageHandler> _logger;

    public CatalogMessageHandler(ILogger<CatalogMessageHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ConsumeResult<string, string> result)
    {
        _logger.LogInformation("Received message ({k}): {v}", result.Message.Key, result.Message.Value);

        return Task.CompletedTask;
    }
}