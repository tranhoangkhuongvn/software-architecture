namespace nShop.Catalog.API.Validators
{
    public class FindCategoryByIdRequestValidator : AbstractValidator<FindCategoryByIdRequest>
    {
        public FindCategoryByIdRequestValidator()
        {
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("CategoryId is required.");
        }
    }
}
