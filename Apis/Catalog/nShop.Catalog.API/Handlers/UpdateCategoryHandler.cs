using nShop.Catalog.API.Helpers;

namespace nShop.Catalog.API.Handlers
{
    public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryRequest, Result>
    {
        private readonly IValidator<UpdateCategoryRequest> validator;
        private readonly IEventRepository eventRepository;
        private readonly IMediator mediator;

        public UpdateCategoryHandler(IValidator<UpdateCategoryRequest> validator, IEventRepository eventRepository, IMediator mediator)
        {
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
            this.eventRepository = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
            this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        public async Task<Result> Handle(UpdateCategoryRequest request, CancellationToken cancellationToken)
        {
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result.Failure(validationResult.Errors.Select(e => new Core.SeedWork.Results.ValidationError(e.PropertyName, e.ErrorMessage)));
            }

            var category = await eventRepository.FindAsync<Category>(request.CategoryId, null, cancellationToken: cancellationToken);
            if (category == null)
            {
                return Result.NotFound();
            }

            category.Update(request.Name, request.Slug, request.ParentId);
            var result = await eventRepository.UpdateAsync(request.CategoryId, category, null, cancellationToken);

            foreach (var @event in category.PendingEvents)
            {
                await mediator.Publish(new DomainEventWrapper(@event), cancellationToken);
            }

            //var categoryUpdatedIntegrationEvent = mapper.Map<Category, CategoryUpdatedIntegrationEvent>(category);

            //await eventBus.PublishAsync(categoryUpdatedIntegrationEvent, cancellationToken);

            return Result.Success();
        }
    }

    public class UpdateCategoryRequest : IRequest<Result>

    {
        public Guid CategoryId { get; set; }
        public Guid ParentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;

        public UpdateCategoryRequest()
        {
        }

        public UpdateCategoryRequest(Guid categoryId, Guid parentId, string name, string slug)
        {
            CategoryId = categoryId;
            ParentId = parentId;
            Name = name;
            Slug = slug;
        }
    }
}
