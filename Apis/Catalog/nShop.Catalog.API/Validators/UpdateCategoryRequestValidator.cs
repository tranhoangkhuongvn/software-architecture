namespace nShop.Catalog.API.Validators
{
    public class UpdateCategoryRequestValidator: AbstractValidator<UpdateCategoryRequest>
    {
        public UpdateCategoryRequestValidator()
        {
            RuleFor(x => x.CategoryId)
                .NotEmpty();
        }
    }
}
