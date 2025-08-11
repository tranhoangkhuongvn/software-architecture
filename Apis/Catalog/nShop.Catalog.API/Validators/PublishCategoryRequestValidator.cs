namespace nShop.Catalog.API.Validators
{
    public class PublishCategoryRequestValidator : AbstractValidator<PublishCategoryRequest>
    {
        public PublishCategoryRequestValidator()
        {
            RuleFor(x => x.CategoryId).NotEmpty();
        }
    }
}
