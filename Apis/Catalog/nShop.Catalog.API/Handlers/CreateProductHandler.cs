using nShop.Catalog.API.Helpers;
using nShop.Core.SeedWork.Results;

namespace nShop.Catalog.API.Handlers
{
    public class CreateProductHandler : IRequestHandler<CreateProductRequest, Result<CreateProductResponse>>
    {
        private readonly IValidator<CreateProductRequest> validator;
        private readonly IEventRepository eventStore;
        private readonly IMediator mediator;
        private readonly IMapper mapper;
        private readonly IEventBus eventBus;

        public CreateProductHandler(IValidator<CreateProductRequest> validator, IEventRepository eventStore, IMediator mediator, IMapper mapper, IEventBus eventBus)
        {
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
            this.eventStore = eventStore ?? throw new ArgumentNullException(nameof(eventStore));
            this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
            this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        }

        public async Task<Result<CreateProductResponse>> Handle(CreateProductRequest command, CancellationToken cancellationToken)
        {
            try
            {
                var validationResult = await validator.ValidateAsync(command, cancellationToken);
                if (!validationResult.IsValid)
                {
                    return Result<CreateProductResponse>.Failure(validationResult.Errors.Select(e => new Core.SeedWork.Results.ValidationError(e.PropertyName, e.ErrorMessage)));
                }

                var category = await eventStore.FindAsync<Category>(command.CategoryId, cancellationToken: cancellationToken);
                if (category == null)
                {
                    return Result<CreateProductResponse>.Failure(new ValidationError("CategoryId", "Category not found"));
                }

                var id = Guid.CreateVersion7();
                var product = Product.Create(id, command.TenantId, command.Name, command.Description, command.CategoryId, command.Tags.ToArray(), command.Slug, command.Images.ToArray(), command.Groups.ToArray());
                var variantId = Guid.CreateVersion7();

                product.AddVariant(variantId, string.Empty, string.Empty, command.Price, command.DiscountPrice, [], true);

                await eventStore.AddAsync(id, product, cancellationToken);

                foreach (var @event in product.PendingEvents)
                {
                    // do not publish Domain Event directly since we use a generic handler
                    await mediator.Publish(new DomainEventWrapper(@event), cancellationToken);
                }

                try
                {
                    var productCreatedEvent = mapper.Map<ProductCreatedIntegrationEvent>(product);
                    await eventBus.PublishAsync(productCreatedEvent, cancellationToken);
                }
                catch (Exception ex)
                {
                    return Result<CreateProductResponse>.Failure(new ValidationError("EventBus", ex.Message));
                }

                //product.ResetEvents();

                return Result<CreateProductResponse>.Success(new CreateProductResponse { ProductId = id });
            }
            catch (Exception ex)
            {
                return Result<CreateProductResponse>.Failure(new ResultError("CreateProductHandler", ex.Message, exception: ex));
            }
        }
    }

    public class CreateProductRequest : IRequest<Result<CreateProductResponse>>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public double Price { get; set; }
        public double DiscountPrice { get; set; }
        public IEnumerable<string> Tags { get; set; } = [];
        public string Slug { get; set; } = string.Empty;
        public IEnumerable<string> Images { get; set; } = [];
        public IEnumerable<Guid> Groups { get; set; } = [];
        public Guid TenantId { get; set; }
    }

    public class CreateProductResponse
    {
        public Guid ProductId { get; set; }
    }
}
