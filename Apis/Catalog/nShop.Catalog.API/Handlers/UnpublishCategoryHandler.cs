using nShop.Catalog.API.Helpers;

namespace nShop.Catalog.API.Handlers
{
    public class UnpublishCategoryHandler : IRequestHandler<UnpublishCategoryRequest, Result>
    {
        private readonly IValidator<UnpublishCategoryRequest> validator;
        private readonly IEventRepository eventStore;
        private readonly IMediator mediator;

        public UnpublishCategoryHandler(IValidator<UnpublishCategoryRequest> validator, IEventRepository eventStore, IMediator mediator)
        {
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
            this.eventStore = eventStore ?? throw new ArgumentNullException(nameof(eventStore));
            this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<Result> Handle(UnpublishCategoryRequest command, CancellationToken cancellationToken)
        {
            var validationResult = await validator.ValidateAsync(command, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result.Failure(validationResult.Errors.Select(e => new Core.SeedWork.Results.ValidationError(e.PropertyName, e.ErrorMessage)));
            }

            var category = await eventStore.FindAsync<Category>(command.CategoryId, null, cancellationToken: cancellationToken);
            if (category == null)
            {
                return Result.NotFound();
            }

            category.Unpublish();

            await eventStore.UpdateAsync(category.CategoryId, category, cancellationToken: cancellationToken);

            foreach (var @event in category.PendingEvents)
            {
                await mediator.Publish(new DomainEventWrapper(@event), cancellationToken);
            }

            //category.ResetEvents();

            return Result.Success();
        }
    }

    public class UnpublishCategoryRequest : IRequest<Result>
    {
        public Guid CategoryId { get; set; }
    }

    public class UnpublishCategoryRequestValidator : AbstractValidator<UnpublishCategoryRequest>
    {
        public UnpublishCategoryRequestValidator()
        {
            RuleFor(x => x.CategoryId).NotEmpty();
        }
    }
}
