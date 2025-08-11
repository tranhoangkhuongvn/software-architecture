namespace nShop.Catalog.API.Validators
{
    public class UnpublishCategoryRequestValidator : AbstractValidator<UnpublishCategoryRequest>
    {
        public UnpublishCategoryRequestValidator()
        {
            RuleFor(x => x.CategoryId).NotEmpty();
        }
    }
}
