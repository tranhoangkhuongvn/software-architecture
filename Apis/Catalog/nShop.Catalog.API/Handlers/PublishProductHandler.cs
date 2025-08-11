using nShop.Catalog.API.Helpers;

namespace nShop.Catalog.API.Handlers
{
    public class PublishProductHandler(IValidator<PublishProductRequest> validator, IEventRepository eventStore, IMediator mediator, IMapper mapper, IEventBus eventBus) : IRequestHandler<PublishProductRequest, Result>
    {
        private readonly IValidator<PublishProductRequest> validator = validator ?? throw new ArgumentNullException(nameof(validator));
        private readonly IEventRepository eventStore = eventStore ?? throw new ArgumentNullException(nameof(eventStore));
        private readonly IMediator mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        private readonly IMapper mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        private readonly IEventBus eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));

        public async Task<Result> Handle(PublishProductRequest command, CancellationToken cancellationToken)
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result.Failure(validationResult.Errors.Select(e => new Core.SeedWork.Results.ValidationError(e.PropertyName, e.ErrorMessage)));
            }

            var product = await eventStore.FindAsync<Product>(command.ProductId, null, cancellationToken: cancellationToken);
            if (product == null)
            {
                return Result.NotFound();
            }

            product.Publish();

            await eventStore.UpdateAsync(product.ProductId, product, cancellationToken: cancellationToken);

            foreach (var @event in product.PendingEvents)
            {
                await mediator.Publish(new DomainEventWrapper(@event), cancellationToken);
            }

            var productPublishedEvent = new ProductPublishedIntegrationEvent()
            {
                ProductId = command.ProductId,
            };
            await eventBus.PublishAsync(productPublishedEvent, cancellationToken);

            return Result.Success();
        }
    }

    public class PublishProductRequest: IRequest<Result>
    {
        public Guid ProductId { get; set; }
    }

    public class PublishProductRequestValidator : AbstractValidator<PublishProductRequest>
    {
        public PublishProductRequestValidator()
        {
            RuleFor(x => x.ProductId).NotEmpty();
        }
    }

}
