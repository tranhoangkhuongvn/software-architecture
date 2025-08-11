using nShop.Shared.Paging;

namespace nShop.Web.Services;
public interface ICatalogService
{
    public Task<IReadOnlyCollection<Category>> GetCategories(Guid tenantId);
    public Task<IReadOnlyCollection<Product>> GetProducts(Guid tenantId, Guid categoryId, PagingRequest paging); 
}

public record Product
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Guid CategoryId { get; init; } 
    public string CategoryName { get; init; } = string.Empty;
    public double PriceFrom { get; init; }
    public double PriceTo { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
    public string[] Tags { get; init; } = [];
}

public record Category
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
}