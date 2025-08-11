using nShop.Core.Api.Abstractions.Models;

namespace nShop.Catalog.Client.Abstractions
{
    public interface ICatalogClient
    {
        Task<Result<Dtos.CategoryDto>> CreateCategoryAsync(Dtos.CategoryDto category, CancellationToken cancellationToken = default);
        Task<Result<Dtos.ProductDto>> CreateProductAsync(Dtos.ProductDto product, CancellationToken cancellationToken = default);
    }
}
