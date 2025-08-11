using nShop.Catalog.API.Helpers;

namespace nShop.Catalog.API.Handlers
{
    public class UnpublishProductHandler(IValidator<UnpublishProductRequest> validator, IEventRepository eventStore, IMediator mediator, IMapper mapper, IEventBus eventBus) : IRequestHandler<UnpublishProductRequest, Result>
    {
        private readonly IValidator<UnpublishProductRequest> validator = validator ?? throw new ArgumentNullException(nameof(validator));
        private readonly IEventRepository eventStore = eventStore ?? throw new ArgumentNullException(nameof(eventStore));
        private readonly IMediator mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        private readonly IMapper mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        private readonly IEventBus eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));


        public async Task<Result> Handle(UnpublishProductRequest command, CancellationToken cancellationToken)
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

            product.Unpublish();

            await eventStore.UpdateAsync(product.ProductId, product, cancellationToken: cancellationToken);

            foreach (var @event in product.PendingEvents)
            {
                await mediator.Publish(new DomainEventWrapper(@event), cancellationToken);
            }

            var productUnpublishedEvent = new ProductUnpublishedIntegrationEvent()
            {
                ProductId = command.ProductId,
            };
            await eventBus.PublishAsync(productUnpublishedEvent, cancellationToken);

            return Result.Success();
        }
    }

    public class UnpublishProductRequest: IRequest<Result>
    {
        public Guid ProductId { get; set; }
    }

    public class UnpublishProductRequestValidator : AbstractValidator<UnpublishProductRequest>
    {
        public UnpublishProductRequestValidator()
        {
            RuleFor(x => x.ProductId).NotEmpty();
        }
    }
}
