using Grpc.Net.Client;
using nShop.Catalog.API;
using nShop.Shared;
using static nShop.Catalog.API.CatalogService;

namespace nShop.IntegrationTests;

public partial class IntegrationTest
{
    [Fact]
    public async Task Create_Product_And_Fulltext_Search_Returns_Success()
    {
        using var channel = GrpcChannel.ForAddress(App.GetEndpoint(ServiceConnectionNames.CatalogApi), new GrpcChannelOptions()
        {
            ServiceConfig = new Grpc.Net.Client.Configuration.ServiceConfig { MethodConfigs = { DefaultGrpcOptions.GetMethodConfig() } }
        });
        var catalogClient = new CatalogServiceClient(channel);

        var createCategoryRequest = new GrpcCreateCategoryRequest
        {
            TenantId = Guid.NewGuid().ToString(),
            ParentId = Guid.Empty.ToString(),
            Name = "Test Category",
            Slug = "test-category"
        };
        var categoryResponse = await catalogClient.CreateCategoryAsync(createCategoryRequest);

        var rands = Guid.NewGuid().ToString();
        var createProductRequest = new GrpcCreateProductRequest()
        {
            TenantId = Guid.NewGuid().ToString(),
            Name = $"Test Product {rands}",
            Description = "Test Product Description",
            CategoryId = categoryResponse.CategoryId,
            Price = 99999,
            Slug = "test-product",
        };
        createProductRequest.Tags.Add(["tag1", "tag2"]);
        createProductRequest.Images.Add(["image1", "image2"]);
        createProductRequest.Groups.Add(Guid.NewGuid().ToString());

        var createProductResponse = await catalogClient.CreateProductAsync(createProductRequest);
        Assert.NotNull(createProductResponse.ProductId);

        createProductRequest.Name = "NOT Found";
        createProductResponse = await catalogClient.CreateProductAsync(createProductRequest);
        Assert.NotNull(createProductResponse.ProductId);

        await Task.Delay(10000);

        var fulltextSearchResponse = await catalogClient.FulltextSearchAsync(new GrpcFulltextSearchRequest()
        {
            Query = rands,
            Paging = new GrpcPaging() { Offset = 0, Limit = 10 }
        });

        // Assert
        Assert.NotNull(fulltextSearchResponse);
        Assert.NotNull(fulltextSearchResponse.Products);
        Assert.NotEmpty(fulltextSearchResponse.Products);
        Assert.Single(fulltextSearchResponse.Products);
        Assert.Equal(createProductRequest.Name, fulltextSearchResponse.Products[0].Name);
    }
}
