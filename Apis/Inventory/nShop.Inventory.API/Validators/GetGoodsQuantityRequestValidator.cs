namespace nShop.Catalog.API.Validators;
public class GetGoodsQuantityRequestValidator : AbstractValidator<GetGoodsQuantityRequest>
{
    public GetGoodsQuantityRequestValidator()
    {
        RuleFor(x => x.TenantId).NotEmpty().WithMessage("TenantId is required.");
        RuleFor(x => x.GoodsIds).NotEmpty().WithMessage("GoodsIds is required.");
    }
}
