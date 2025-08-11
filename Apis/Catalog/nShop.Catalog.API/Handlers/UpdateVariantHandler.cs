using nShop.Catalog.API.Helpers;
using nShop.Core.SeedWork.Results;

namespace nShop.Catalog.API.Handlers
{
    public class UpdateVariantHandler : IRequestHandler<UpdateVariantRequest, Result<UpdateVariantResponse>>
    {
        private readonly IValidator<UpdateVariantRequest> validator;
        private readonly IEventRepository eventStore;
        private readonly IMediator mediator;
        private readonly ILogger<UpdateVariantHandler> logger;

        public UpdateVariantHandler(IValidator<UpdateVariantRequest> validator, IEventRepository eventStore, IMediator mediator, ILogger<UpdateVariantHandler> logger)
        {
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
            this.eventStore = eventStore ?? throw new ArgumentNullException(nameof(eventStore));
            this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
            this.logger = logger;
        }

        public async Task<Result<UpdateVariantResponse>> Handle(UpdateVariantRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var validationResult = await validator.ValidateAsync(request, cancellationToken);
                if (!validationResult.IsValid)
                {
                    return Result<UpdateVariantResponse>.Failure(validationResult.Errors.Select(e => new ValidationError(e.PropertyName, e.ErrorMessage)));
                }

                var product = await eventStore.FindAsync<Product>(request.ProductId, cancellationToken: cancellationToken);
                if (product == null)
                {
                    return Result<UpdateVariantResponse>.Failure(new ValidationError("ProductId", "Product not found"));
                }

                product.UpdateVariant(
                    request.VariantId, 
                    request.Name,
                    request.Sku);

                await eventStore.UpdateAsync(product.Id, product, cancellationToken: cancellationToken);

                foreach (var @event in product.PendingEvents)
                {
                    await mediator.Publish(new DomainEventWrapper(@event), cancellationToken);
                }

                return Result<UpdateVariantResponse>.Success(new UpdateVariantResponse() { VariantId = request.VariantId });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating variant");
                return Result<UpdateVariantResponse>.Failure(new ResultError("UpdateVariantError", ex.Message));
            }
        }
    }

    public class UpdateVariantRequest : IRequest<Result<UpdateVariantResponse>>
    {
        public Guid VariantId { get; set; }
        public Guid ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
    }

    public class UpdateVariantResponse
    {
        public Guid VariantId { get; set; }
    }

    public class UpdateVariantValidator : AbstractValidator<UpdateVariantRequest>
    {
        public UpdateVariantValidator()
        {
            RuleFor(x => x.VariantId).NotEmpty().WithMessage("VariantId is required.");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
        }
    }

}
