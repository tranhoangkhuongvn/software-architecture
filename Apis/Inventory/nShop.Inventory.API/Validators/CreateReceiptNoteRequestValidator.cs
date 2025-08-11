namespace nShop.Catalog.API.Validators;
public class CreateReceiptNoteRequestValidator : AbstractValidator<CreateReceiptNoteRequest>
{
    public CreateReceiptNoteRequestValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty().WithMessage("TenantId is required.");
        RuleFor(x => x.WarehouseId).NotEmpty().WithMessage("WarehouseId is required.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Items is required.");
    }
}
