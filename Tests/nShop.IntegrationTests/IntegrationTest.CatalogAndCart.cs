using Grpc.Net.Client;
using nShop.Catalog.API;
using nShop.Shared;
using nShop.ShoppingCart.API;
using static nShop.Catalog.API.CatalogService;

namespace nShop.IntegrationTests;

public partial class IntegrationTest
{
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
            new GrpcVariationDimension {
                Name = "Color",
                DisplayName = "Color",
                DisplayStyle = GrpcVariationDimensionDisplayStyles.Color,
            },
            new GrpcVariationDimension {
                Name = "Size",
                DisplayName = "Size",
                DisplayStyle = GrpcVariationDimensionDisplayStyles.Text,
            }
        ];

        dimensions[0].Values.Add(["Red", "Green", "Blue"]);
        dimensions[1].Values.Add(["S", "M", "L"]);

        addVariationDimensionsRequest.Dimensions.AddRange(dimensions);

        await catalogClient.AddVariationDimensionsAsync(addVariationDimensionsRequest);

        List<GrpcDimensionValue> dimensionValues =
        [
            new GrpcDimensionValue { Name = "Color", Value = "Red" },
            new GrpcDimensionValue { Name = "Size", Value = "S" }
        ];
        var addVariantRequest = new GrpcAddVariantRequest()
        {
            ProductId = createProductResponse.ProductId,
            Name = "Red, S",
            Sku = "SKU-1",
            Price = 99999,
            DiscountPrice = 0,
        };
        addVariantRequest.DimensionValues.AddRange(dimensionValues);

        await catalogClient.AddVariantAsync(addVariantRequest);

        dimensionValues = [
            new() { Name = "Color", Value = "Green" },
            new() { Name = "Size", Value = "L" }
        ];
        addVariantRequest = new GrpcAddVariantRequest()
        {
            ProductId = createProductResponse.ProductId,
            Name = "Green, L",
            Sku = "SKU-2",
            Price = 99999,
            DiscountPrice = 0,
        };
        addVariantRequest.DimensionValues.AddRange(dimensionValues);

        await catalogClient.AddVariantAsync(addVariantRequest);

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
        Assert.Equal(new[] { "Red", "Green", "Blue" }, findResponse.Product.VariationDimensions[0].Values);
        Assert.Equal(new[] { "S", "M", "L" }, findResponse.Product.VariationDimensions[1].Values);

        Assert.Equal(3, findResponse.Product.Variants.Count);

        Assert.True(findResponse.Product.Variants[0].IsDefault);

        Assert.False(findResponse.Product.Variants[1].IsDefault);
        Assert.Equal("Red, S", findResponse.Product.Variants[1].Name);
        Assert.Equal("SKU-1", findResponse.Product.Variants[1].Sku);
        Assert.Equal(99999, findResponse.Product.Variants[1].Price);
        Assert.Equal(0, findResponse.Product.Variants[1].DiscountPrice);
        Assert.Equal(["Color", "Size"], findResponse.Product.Variants[1].DimensionValues.Select(d => d.Name));
        Assert.Equal(["Red", "S"], findResponse.Product.Variants[1].DimensionValues.Select(d => d.Value));

        Assert.False(findResponse.Product.Variants[2].IsDefault);
        Assert.Equal("Green, L", findResponse.Product.Variants[2].Name);
        Assert.Equal("SKU-2", findResponse.Product.Variants[2].Sku);
        Assert.Equal(99999, findResponse.Product.Variants[2].Price);
        Assert.Equal(0, findResponse.Product.Variants[2].DiscountPrice);
        Assert.Equal(["Color", "Size"], findResponse.Product.Variants[2].DimensionValues.Select(d => d.Name));
        Assert.Equal(["Green", "L"], findResponse.Product.Variants[2].DimensionValues.Select(d => d.Value));

        var updateVariantRequest = new GrpcUpdateVariantRequest()
        {
            ProductId = findResponse.Product.Id,
            VariantId = findResponse.Product.Variants[1].Id,
            Name = "Red, S Updated",
            Sku = "SKU-1-Updated",
        };
        var updateVariantResponse = await catalogClient.UpdateVariantAsync(updateVariantRequest);
        Assert.NotNull(updateVariantResponse);

        var updateVariantPriceRequest = new GrpcUpdateVariantPriceRequest()
        {
            ProductId = findResponse.Product.Id,
            VariantId = findResponse.Product.Variants[2].Id,
            Price = 28363,
            DiscountPrice = 19999,
        };
        var updateVariantPriceResponse = await catalogClient.UpdateVariantPriceAsync(updateVariantPriceRequest);
        Assert.NotNull(updateVariantPriceResponse);

        await Task.Delay(6000);

        findResponse = await catalogClient.FindProductByIdAsync(new GrpcFindProductByIdRequest() { ProductId = createProductResponse.ProductId });

        // Assert
        Assert.NotNull(findResponse);
        Assert.Equal(updateVariantRequest.Name, findResponse.Product.Variants[1].Name);
        Assert.Equal(updateVariantRequest.Sku, findResponse.Product.Variants[1].Sku);
        Assert.Equal(updateVariantPriceRequest.Price, findResponse.Product.Variants[2].Price);
        Assert.Equal(updateVariantPriceRequest.DiscountPrice, findResponse.Product.Variants[2].DiscountPrice);
    }

    [Fact]
    public async Task Update_Product_And_Cart_Gets_Updated_Returns_Success()
    {
        using var catalogChannel = GrpcChannel.ForAddress(App.GetEndpoint(ServiceConnectionNames.CatalogApi), new GrpcChannelOptions()
        {
            ServiceConfig = new Grpc.Net.Client.Configuration.ServiceConfig { MethodConfigs = { DefaultGrpcOptions.GetMethodConfig() } }
        });

        using var shoppingCartChannel = GrpcChannel.ForAddress(App.GetEndpoint(ServiceConnectionNames.ShoppingCartApi), new GrpcChannelOptions()
        {
            ServiceConfig = new Grpc.Net.Client.Configuration.ServiceConfig { MethodConfigs = { DefaultGrpcOptions.GetMethodConfig() } }
        });

        var catalogClient = new CatalogServiceClient(catalogChannel);
        var shoppingCartClient = new ShoppingCartService.ShoppingCartServiceClient(shoppingCartChannel);

        var tenantId = Guid.NewGuid().ToString();

        var createCategoryRequest = new GrpcCreateCategoryRequest
        {
            TenantId = tenantId,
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

        await Task.Delay(5000);

        var findResponse = await catalogClient.FindProductByIdAsync(new GrpcFindProductByIdRequest() { ProductId = createProductResponse.ProductId });
        // Assert
        Assert.NotNull(findResponse);
        Assert.Equal(createProductResponse.ProductId, findResponse.Product.Id);

        var cartId = Guid.NewGuid();
        var items = new List<GrpcCartItem>() {
            new() {
                VariantId = findResponse.Product.Variants[0].Id,
                VariantName = findResponse.Product.Variants[0].Name,
                ProductId = findResponse.Product.Id,
                ProductName = findResponse.Product.Name,
                Quantity = 123,
                Price = 100000,
                DiscountPrice = 99999
            }
        };

        var cartContent = new GrpcCart()
        {
            Id = cartId.ToString(),
            BuyerId = Guid.NewGuid().ToString(),
            TenantId = tenantId,
        };
        cartContent.Items.AddRange(items);

        var cart = await shoppingCartClient.CreateOrUpdateAsync(new GrpcCreateOrUpdateCartRequest() { Cart = cartContent });
        Assert.NotNull(cart);

        var cartResponse = await shoppingCartClient.GetCartAsync(new GrpcGetCartRequest() { CartId = cartId.ToString() });
        Assert.NotNull(cartResponse);
        Assert.Single(cartResponse.Cart.Items);
        Assert.Equal(findResponse.Product.Variants[0].Id, cartResponse.Cart.Items[0].VariantId);
        Assert.Equal(findResponse.Product.Id, cartResponse.Cart.Items[0].ProductId);
        Assert.Equal(findResponse.Product.Name, cartResponse.Cart.Items[0].ProductName);
        Assert.Equal(findResponse.Product.Variants[0].Name, cartResponse.Cart.Items[0].VariantName);
        Assert.Equal(items.First().Quantity, cartResponse.Cart.Items[0].Quantity);
        Assert.Equal(items.First().Price, cartResponse.Cart.Items[0].Price);
        Assert.Equal(items.First().DiscountPrice, cartResponse.Cart.Items[0].DiscountPrice);

        // now we update product price and expect that shopping cart will be updated
        var updateVariantPriceRequest = new GrpcUpdateVariantPriceRequest()
        {
            ProductId = findResponse.Product.Id,
            VariantId = findResponse.Product.Variants[0].Id,
            Price = 999999.9999,
            DiscountPrice = 777777.9999,
        };
        await catalogClient.UpdateVariantPriceAsync(updateVariantPriceRequest);

        await Task.Delay(3000);

        cartResponse = await shoppingCartClient.GetCartAsync(new GrpcGetCartRequest() { CartId = cartId.ToString() });
        Assert.NotNull(cartResponse);
        Assert.Single(cartResponse.Cart.Items);
        Assert.Equal(findResponse.Product.Variants[0].Id, cartResponse.Cart.Items[0].VariantId);
        Assert.Equal(items.First().Quantity, cartResponse.Cart.Items[0].Quantity);
        Assert.Equal(updateVariantPriceRequest.Price, cartResponse.Cart.Items[0].Price);
        Assert.Equal(updateVariantPriceRequest.DiscountPrice, cartResponse.Cart.Items[0].DiscountPrice);

        var updateVariantRequest = new GrpcUpdateVariantRequest()
        {
            ProductId = findResponse.Product.Id,
            VariantId = findResponse.Product.Variants[0].Id,
            Name = "Updated Variant Name",
        };
        await catalogClient.UpdateVariantAsync(updateVariantRequest);

        await Task.Delay(3000);

        cartResponse = await shoppingCartClient.GetCartAsync(new GrpcGetCartRequest() { CartId = cartId.ToString() });
        Assert.NotNull(cartResponse);
        Assert.Single(cartResponse.Cart.Items);
        Assert.Equal(findResponse.Product.Variants[0].Id, cartResponse.Cart.Items[0].VariantId);
        Assert.Equal(items.First().Quantity, cartResponse.Cart.Items[0].Quantity);
        Assert.Equal(updateVariantRequest.Name, cartResponse.Cart.Items[0].VariantName);
    }

}
