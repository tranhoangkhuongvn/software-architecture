using Grpc.Net.Client;
using nShop.Catalog.API;
using nShop.Catalog.Client.Abstractions.Dtos;
using nShop.Shared;
using static nShop.Catalog.API.CatalogService;

namespace nShop.IntegrationTests;

public partial class IntegrationTest
{
    [Fact]
    public async Task Create_Products_And_Reread_Success()
    {
        using var channel = GrpcChannel.ForAddress(App.GetEndpoint(ServiceConnectionNames.CatalogApi), new GrpcChannelOptions()
        {
            ServiceConfig = new Grpc.Net.Client.Configuration.ServiceConfig { MethodConfigs = { DefaultGrpcOptions.GetMethodConfig() } }
        });

        var catalogClient = new CatalogServiceClient(channel);

        var tenantId = Guid.NewGuid();
        var tenantIdString = tenantId.ToString();

        var createCategoryRequest = new GrpcCreateCategoryRequest
        {

            TenantId = tenantId.ToString(),
            ParentId = Guid.Empty.ToString(),
            Name = RandomString(100),
            Slug = RandomString(100)
        };
        var categoryResponse = await catalogClient.CreateCategoryAsync(createCategoryRequest);
        var categoryId = Guid.Parse(categoryResponse.CategoryId);

        var products = new List<ProductDto>();

        for (int i = 0; i < 10; i++)
        {
            var dimensions = new List<VariationDimensionDto>();

            for (int ii = 0; ii < 10; ii++)
            {
                dimensions.Add(new VariationDimensionDto()
                {
                    Name = RandomString(100),
                    DisplayName = RandomString(100),
                    DisplayStyle = Catalog.DomainEvents.VariationDisplayStyles.Text,
                    Values = [RandomString(30), RandomString(30), RandomString(30), RandomString(30), RandomString(30), RandomString(30), RandomString(30), RandomString(30), RandomString(30), RandomString(30)]
                });
            }

            var variants = new List<ProductVariantDto>();
            for (int i_d = 0; i_d < dimensions.Count; i_d++) // 10 == dimension.Values.Length
            {
                for (int i_d_v = 0; i_d_v < dimensions[i_d].Values.Length; i_d_v++)
                {
                    var variant = new ProductVariantDto()
                    {
                        Name = RandomString(100),
                        Sku = RandomString(100),
                        Price = 99999 + i,
                        DiscountPrice = 88888 + i,
                        DimensionValues = []
                    };
                    for (int i_d_ = 0; i_d_ < dimensions.Count; i_d_++)
                    {
                        variant.DimensionValues.Add(new ProductVariantValueDto() { Name = dimensions[i_d_].Name, Value = dimensions[i_d_].Values[i_d_v] });
                    }
                    variants.Add(variant);
                }
            }

            var product = new ProductDto()
            {
                TenantId = tenantId,
                Name = RandomString(100),
                Description = RandomString(500),
                CategoryId = categoryId,
                Slug = RandomString(100),
                VariationDimensions = dimensions,
                Tags = [RandomString(20), RandomString(20), RandomString(20), RandomString(20), RandomString(20)],
                Images = [RandomString(20), RandomString(20), RandomString(20), RandomString(20), RandomString(20)],
                Groups = [Guid.NewGuid()],
                Variants = variants
            };

            products.Add(product);
        }

        int j = 1;
        foreach (var product in products)
        {
            Console.WriteLine($"Creating product {j++}...");

            var createProductRequest = new GrpcCreateProductRequest()
            {
                TenantId = tenantIdString,
                Name = product.Name,
                Description = product.Description,
                CategoryId = categoryResponse.CategoryId,
                Price = product.Variants.First().Price,
                Slug = product.Slug,
            };
            createProductRequest.Tags.Add(product.Tags);
            createProductRequest.Images.Add(product.Images);
            foreach (var group in product.Groups)
            {
                createProductRequest.Groups.Add(group.ToString());
            }

            var createProductResponse = await catalogClient.CreateProductAsync(createProductRequest);

            Assert.NotNull(createProductResponse.ProductId);
            product.Id = Guid.Parse(createProductResponse.ProductId);

            var addVariationDimensionsRequest = new GrpcAddVariationDimensionsRequest()
            {
                ProductId = createProductResponse.ProductId
            };

            var dimensions = product.VariationDimensions.Select(
                d => new GrpcVariationDimension()
                {
                    Name = d.Name,
                    DisplayName = d.DisplayName,
                    DisplayStyle = d.DisplayStyle == Catalog.DomainEvents.VariationDisplayStyles.Text ? GrpcVariationDimensionDisplayStyles.Text : GrpcVariationDimensionDisplayStyles.Color,
                    Values = { d.Values }
                }
            );

            addVariationDimensionsRequest.Dimensions.AddRange(dimensions);

            await catalogClient.AddVariationDimensionsAsync(addVariationDimensionsRequest);

            foreach (var variant in product.Variants)
            {
                List<GrpcDimensionValue> dimensionValues = variant.DimensionValues.Select(
                    d => new GrpcDimensionValue() { Name = d.Name, Value = d.Value }
                ).ToList();

                var addVariantRequest = new GrpcAddVariantRequest()
                {
                    ProductId = createProductResponse.ProductId,
                    Name = variant.Name,
                    Sku = variant.Sku,
                    Price = variant.Price,
                    DiscountPrice = variant.DiscountPrice,
                };
                addVariantRequest.DimensionValues.AddRange(dimensionValues);

                await catalogClient.AddVariantAsync(addVariantRequest);
            }

            await Task.Delay(1000);
        }

        await Task.Delay(5000);

        foreach (var product in products)
        {
            var productIdString = product.Id.ToString();
            var findResponse = await catalogClient.FindProductByIdAsync(new GrpcFindProductByIdRequest() { ProductId = productIdString });

            // Assert
            Assert.NotNull(findResponse);

            Assert.Equal(product.Id.ToString(), findResponse.Product.Id);
            Assert.Equal(product.TenantId.ToString(), findResponse.Product.TenantId);
            Assert.Equal(product.Name, findResponse.Product.Name);
            Assert.Equal(product.Description, findResponse.Product.Description);
            Assert.Equal(product.CategoryId.ToString(), findResponse.Product.CategoryId);
            Assert.Equal(product.Tags, findResponse.Product.Tags);
            Assert.Equal(product.Slug, findResponse.Product.Slug);
            Assert.Equal(product.Images, findResponse.Product.Images);
            Assert.Equal(product.Groups.Select(g => g.ToString()).ToArray(), findResponse.Product.Groups);

            Assert.Equal(product.VariationDimensions.Count, findResponse.Product.VariationDimensions.Count);
            for (int i = 0; i < product.VariationDimensions.Count; i++)
            {
                Assert.Equal(product.VariationDimensions[i].Name, findResponse.Product.VariationDimensions[i].Name);
                Assert.Equal(product.VariationDimensions[i].DisplayName, findResponse.Product.VariationDimensions[i].DisplayName);
                Assert.Equal(product.VariationDimensions[i].DisplayStyle == Catalog.DomainEvents.VariationDisplayStyles.Text ? GrpcVariationDimensionDisplayStyles.Text : GrpcVariationDimensionDisplayStyles.Color, findResponse.Product.VariationDimensions[i].DisplayStyle);
                Assert.Equal(product.VariationDimensions[i].Values, findResponse.Product.VariationDimensions[i].Values);
            }

            Assert.Equal(product.Variants.Count + 1, findResponse.Product.Variants.Count);

            Assert.True(findResponse.Product.Variants[0].IsDefault);

            for (int i = 1; i <= product.Variants.Count; i++)
            {
                Assert.False(findResponse.Product.Variants[i].IsDefault);
                Assert.Equal(product.Variants[i - 1].Name, findResponse.Product.Variants[i].Name);
                Assert.Equal(product.Variants[i - 1].Sku, findResponse.Product.Variants[i].Sku);
                Assert.Equal(product.Variants[i - 1].Price, findResponse.Product.Variants[i].Price);
                Assert.Equal(product.Variants[i - 1].DiscountPrice, findResponse.Product.Variants[i].DiscountPrice);
                Assert.Equal(product.Variants[i - 1].DimensionValues.Select(d => d.Name), findResponse.Product.Variants[i].DimensionValues.Select(d => d.Name));
                Assert.Equal(product.Variants[i - 1].DimensionValues.Select(d => d.Value), findResponse.Product.Variants[i].DimensionValues.Select(d => d.Value));
            }
        }
    }

    static Random _random = new();
    static string RandomString(int length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        return new string(Enumerable.Repeat(chars, length)
          .Select(s => s[_random.Next(s.Length)]).ToArray());
    }
}
