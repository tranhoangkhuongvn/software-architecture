using nShop.Shared.Paging;
using static nShop.Catalog.API.CatalogService;

namespace nShop.Web.Services
{
    public class CatalogService: ICatalogService
    {
        private readonly CatalogServiceClient _client;

        public CatalogService(CatalogServiceClient client)
        {
            _client = client;
        }

        public Task<IReadOnlyCollection<Category>> GetCategories(Guid tenantId)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyCollection<Product>> GetProducts(Guid tenantId, Guid categoryId, PagingRequest paging)
        {
            throw new NotImplementedException();
        }
    }
}
