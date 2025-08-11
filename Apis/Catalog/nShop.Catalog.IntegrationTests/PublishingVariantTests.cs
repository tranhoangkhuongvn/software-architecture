using Grpc.Net.Client;
using nShop.Catalog.API;
using nShop.Shared;
using Xunit.Abstractions;
using static nShop.Catalog.API.CatalogService;

namespace nShop.Catalog.IntegrationTests.Tests;

public class PublishingVariantTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public PublishingVariantTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

   
 
    [Fact]
    public async Task Publish_Variant_And_Update_Shopping_Cart_Success()
    {
        // Arrange
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.nShop_AppHost>();
        appHost.RegisterDefaults();

        // To output logs to the xUnit.net ITestOutputHelper, consider adding a package from https://www.nuget.org/packages?q=xunit+logging

        await using var app = await appHost.BuildAsync();
        await app.WaitForCatalogResourcesAsync();

        using var channel = GrpcChannel.ForAddress(app.GetEndpoint(ServiceConnectionNames.CatalogApi), new GrpcChannelOptions()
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

        var createProductRequest = new GrpcCreateProductRequest()
        {
            TenantId = Guid.NewGuid().ToString(),
            Name = "Test Product",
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

        var addVariationDimensionsRequest = new GrpcAddVariationDimensionsRequest()
        {
            ProductId = createProductResponse.ProductId
        };

        GrpcVariationDimension[] dimensions = [
                new () {
                    Name = "Color",
                    DisplayName = "Color",
                    DisplayStyle = GrpcVariationDimensionDisplayStyles.Color,
                },
                new () {
                Name = "Size",
                DisplayName = "Size",
                DisplayStyle = GrpcVariationDimensionDisplayStyles.Text,
            }
        ];

        dimensions[0].Values.Add(["Red", "Green", "Blue"]);
        dimensions[1].Values.Add(["S", "M", "L"]);

        addVariationDimensionsRequest.Dimensions.AddRange(dimensions);

        await catalogClient.AddVariationDimensionsAsync(addVariationDimensionsRequest);

        await Task.Delay(6000);

        var findResponse = await catalogClient.FindProductByIdAsync(new GrpcFindProductByIdRequest() { ProductId = createProductResponse.ProductId });

        // Assert
        Assert.NotNull(findResponse);

        Assert.Equal(createProductResponse.ProductId, findResponse.Product.Id);
        Assert.Equal(createProductRequest.TenantId, findResponse.Product.TenantId);
        Assert.Equal(createProductRequest.Name, findResponse.Product.Name);
        Assert.Equal(createProductRequest.Description, findResponse.Product.Description);
        Assert.Equal(createProductRequest.CategoryId, findResponse.Product.CategoryId);
        Assert.Equal(createProductRequest.Tags, findResponse.Product.Tags);
        Assert.Equal(createProductRequest.Slug, findResponse.Product.Slug);
        Assert.Equal(createProductRequest.Images, findResponse.Product.Images);
        Assert.Equal(createProductRequest.Groups, findResponse.Product.Groups);

        Assert.Equal(2, findResponse.Product.VariationDimensions.Count);
        Assert.Equal("Color", findResponse.Product.VariationDimensions[0].Name);
        Assert.Equal("Size", findResponse.Product.VariationDimensions[1].Name);
        Assert.Equal(["Red", "Green", "Blue"], findResponse.Product.VariationDimensions[0].Values);
        Assert.Equal(["S", "M", "L"], findResponse.Product.VariationDimensions[1].Values);
    }

}
