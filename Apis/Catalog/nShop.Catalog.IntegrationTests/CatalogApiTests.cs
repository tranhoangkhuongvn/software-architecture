using Grpc.Net.Client;
using nShop.Catalog.API;
using nShop.Shared;
using Xunit;
using Xunit.Abstractions;
using static nShop.Catalog.API.CatalogService;

namespace nShop.Catalog.IntegrationTests.Tests;

public class CatalogApiTests: IClassFixture<TestClassFixture>
{
    public global::Aspire.Hosting.DistributedApplication App { get; }

    public CatalogApiTests(TestClassFixture testClassFixture)
    {
        this.App = testClassFixture.App;
    }

    [Fact]
    public async Task Create_Category_Returns_Success()
    {
        using var channel = GrpcChannel.ForAddress(App.GetEndpoint(ServiceConnectionNames.CatalogApi), new GrpcChannelOptions()
        {
            ServiceConfig = new Grpc.Net.Client.Configuration.ServiceConfig { MethodConfigs = { DefaultGrpcOptions.GetMethodConfig() } }
        });
        var catalogClient = new CatalogServiceClient(channel);

        var id = Guid.NewGuid();
        // Act

        var request = new GrpcCreateCategoryRequest
        {
            TenantId = id.ToString(),
            ParentId = Guid.Empty.ToString(),
            Name = "Test Category",
            Slug = "test-category"
        };
        var response = await catalogClient.CreateCategoryAsync(request);

        await Task.Delay(6000);

        var findResponse = await catalogClient.FindCategoryByIdAsync(
            new GrpcFindCategoryByIdRequest { CategoryId = id.ToString() }
            );

        // Assert
        Assert.NotNull(response);

        Assert.NotNull(findResponse);
        Assert.Equal(response.CategoryId, findResponse.Category.Id);
        Assert.Equal(request.TenantId, findResponse.Category.TenantId);
        Assert.Equal(request.ParentId, findResponse.Category.ParentId);
        Assert.Equal(request.Name, findResponse.Category.Name);
        Assert.Equal(request.Slug, findResponse.Category.Slug);

    }

    [Fact]
    public async Task Create_Product_And_Find_Returns_Success()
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

        await Task.Delay(3000);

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
    }

    [Fact]
    public async Task Create_Product_And_Add_Variants_Returns_Success()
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
