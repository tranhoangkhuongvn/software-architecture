using nShop.Catalog.API.Helpers;
using nShop.Core.SeedWork.Results;

namespace nShop.Catalog.API.Handlers;
public class CreateCategoryHandler : IRequestHandler<CreateCategoryRequest, Result<CreateCategoryResponse>>
{
    private readonly IValidator<CreateCategoryRequest> validator;
    private readonly IEventRepository eventStore;
    private readonly IMediator mediator;
    private readonly IMapper mapper;
    private readonly IEventBus eventBus;

    public CreateCategoryHandler(IValidator<CreateCategoryRequest> validator, IEventRepository eventStore, IMediator mediator, IMapper mapper, IEventBus eventBus)
    {
        this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        this.eventStore = eventStore ?? throw new ArgumentNullException(nameof(eventStore));
        this.mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        this.mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        this.eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
    }

    public async Task<Result<CreateCategoryResponse>> Handle(CreateCategoryRequest command, CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(command, cancellationToken);
        if (!validationResult.IsValid)
        {
            return Result<CreateCategoryResponse>.Failure(validationResult.Errors.Select(e => new Core.SeedWork.Results.ValidationError(e.PropertyName, e.ErrorMessage)));
        }

        if (command.ParentId != Guid.Empty)
        {
            var parentCategory = await eventStore.FindAsync<Category>(command.ParentId, cancellationToken: cancellationToken);
            if (parentCategory == null)
            {
                return Result<CreateCategoryResponse>.Failure(new ValidationError("ParentId", "Parent category not found"));
            }
        }

        var id = Guid.CreateVersion7();
        var category = Category.Create(id, command.TenantId, command.ParentId, command.Name, command.Slug);

        await eventStore.AddAsync(id, category, cancellationToken);

        foreach (var @event in category.PendingEvents)
        {
            await mediator.Publish(new DomainEventWrapper(@event), cancellationToken);
        }

        try
        {
            var categoryCreatedEvent = mapper.Map<CategoryCreatedIntegrationEvent>(category);
            await eventBus.PublishAsync(categoryCreatedEvent, cancellationToken);
        }
        catch (Exception ex)
        {
            return Result<CreateCategoryResponse>.Failure(new ValidationError("EventBus", ex.Message));
        }


        return Result<CreateCategoryResponse>.Success(new CreateCategoryResponse { Id = id });
    }
}

public class CreateCategoryRequest: IRequest<Result<CreateCategoryResponse>>
{
    public Guid TenantId { get; set; }
    public Guid ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
}

public class CreateCategoryResponse
{
    public Guid Id { get; set; }
}
