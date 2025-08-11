namespace nShop.Catalog.API.Validators
{
    public class UpdateProductRequestValidator : AbstractValidator<UpdateProductRequest>
    {
        public UpdateProductRequestValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("ProductId is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("ProductName is required.")
                .MaximumLength(100).WithMessage("ProductName must not exceed 100 characters.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("ProductDescription is required.")
                .MaximumLength(500).WithMessage("ProductDescription must not exceed 500 characters.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("CategoryId is required.");

            RuleFor(x => x.Tags)
                .NotNull().WithMessage("Tags are required.")
                .Must(tags => tags.Count() <= 10).WithMessage("Tags must not exceed 10 items.");

            RuleFor(x => x.Slug)
                .NotEmpty().WithMessage("Slug is required.")
                .MaximumLength(100).WithMessage("Slug must not exceed 100 characters.");
        }
    }
}
