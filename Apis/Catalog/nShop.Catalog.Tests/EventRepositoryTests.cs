using Microsoft.Extensions.DependencyInjection;
using nShop.Catalog.Aggregates;
using nShop.Catalog.DomainEvents;
using nShop.Core.SeedWork;

namespace nShop.Catalog.Tests;

public class EventRepositoryTests : IClassFixture<SUTWebApplicationFactory<Program>>
{
    private readonly SUTWebApplicationFactory<Program> context;

    public EventRepositoryTests(SUTWebApplicationFactory<Program> context)
    {
        this.context = context;
    }

    [Fact]
    public async Task Load_And_Save_Product_Using_EventRepository_TestAsync()
    {
        // Arrange
        var product = Product.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test Product",
            "Test Product Description",
            Guid.NewGuid(),
            ["tag1", "tag2"],
            "test-product",
            ["image1", "image2"],
            [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()]
            );

        var repo = context.Services.GetRequiredService<IEventRepository>();

        // Act
        await repo.AddAsync(product.CategoryId, product, CancellationToken.None);

        var result = await repo.FindAsync<Product>(product.CategoryId, cancellationToken: CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(product.CategoryId, result.CategoryId);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(product.Description, result.Description);
        Assert.Equal(product.CategoryId, result.CategoryId);
        Assert.Equal(product.Tags, result.Tags);
        Assert.Equal(product.Slug, result.Slug);
        Assert.Equal(product.Images, result.Images);
        Assert.Equal(product.Groups, result.Groups);
    }

    [Fact]
    public async Task Update_Product_Using_EventRepository_TestAsync()
    {
        // Arrange
        var product = Product.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Test Product",
            "Test Product Description",
            Guid.NewGuid(),
            ["tag1", "tag2"],
            "test-product",
            ["image1", "image2"],
            [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()]
            );

        var repo = context.Services.GetRequiredService<IEventRepository>();

        // Act
        await repo.AddAsync(product.CategoryId, product, CancellationToken.None);
        product.ResetEvents();

        product.Update(
            "Updated Test Product",
            "Updated Test Product Description",
            product.CategoryId,
            ["tag1", "tag2", "tag3"],
            "updated-test-product",
            ["image1", "image2", "image3"],
            [Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()]
            );

        product.Publish();

        await repo.UpdateAsync(product.CategoryId, product, cancellationToken: CancellationToken.None);

        var result = await repo.FindAsync<Product>(product.CategoryId, cancellationToken: CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(result.CategoryId, product.CategoryId);
        Assert.Equal(result.Name, product.Name);
        Assert.Equal(result.Description, product.Description);
        Assert.Equal(result.CategoryId, product.CategoryId);
        Assert.Equal(result.Tags, product.Tags);
        Assert.Equal(result.Slug, product.Slug);
        Assert.Equal(result.Images, product.Images);
        Assert.Equal(result.Groups, product.Groups);

        Assert.Equal(ProductStates.Published, product.State);
    }

    [Fact]
    public async Task CreateProduct_With_Variants_ShouldBeOk()
    {
        // Arrange
        var id = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var name = "Test Product";
        var description = "Test Description";
        var categoryId = Guid.NewGuid();
        var tags = new string[] { "tag1", "tag2" };
        var slug = "test-product";
        var images = new string[] { "image1", "image2" };
        var groups = new Guid[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };

        var dimensionName1 = "Size";
        var dimensionDisplayName1 = "Product Size";
        var dimensionDisplayStyle1 = VariationDisplayStyles.Text;
        var dimensionValues1 = new string[] { "Small", "Medium", "Large" };

        var dimensionName2 = "Color";
        var dimensionDisplayName2 = "Product Color";
        var dimensionDisplayStyle2 = VariationDisplayStyles.Color;
        var dimensionValues2 = new string[] { "Red", "Green", "Blue" };

        // Act
        var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);
        product.AddVariationDimension(dimensionName1, dimensionDisplayName1, dimensionDisplayStyle1, dimensionValues1);
        product.AddVariationDimension(dimensionName2, dimensionDisplayName2, dimensionDisplayStyle2, dimensionValues2);

        //Act
        product.AddVariant(Guid.NewGuid(), "Small", "SKU-001", 100, 90, new[] { new VariantDimensionValue { Name = "Size", Value = "Small" }, new VariantDimensionValue { Name = "Color", Value = "Red" } }, false);
        product.AddVariant(Guid.NewGuid(), "Medium", "SKU-002", 150, 120, new[] { new VariantDimensionValue { Name = "Size", Value = "Medium" }, new VariantDimensionValue { Name = "Color", Value = "Blue" } }, false);

        var repo = context.Services.GetRequiredService<IEventRepository>();
        await repo.AddAsync(product.Id, product, CancellationToken.None);

        var result = await repo.FindAsync<Product>(product.Id, cancellationToken: CancellationToken.None);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(id, result.Id);
        Assert.Equal(tenantId, result.TenantId);
        Assert.Equal(name, result.Name);
        Assert.Equal(description, result.Description);
        Assert.Equal(categoryId, result.CategoryId);
        Assert.Equal(tags, result.Tags);
        Assert.Equal(slug, result.Slug);
        Assert.Equal(images, result.Images);
        Assert.Equal(groups, result.Groups);

        Assert.Equal(2, result.Variants.Count);
        Assert.Equal("Small", result.Variants[0].Name);
        Assert.Equal("SKU-001", result.Variants[0].Sku);
        Assert.Equal(100, result.Variants[0].Price);
        Assert.Equal(90, result.Variants[0].DiscountPrice);
        Assert.Equal(2, result.Variants[0].VariantDimensionValues.Count);
        Assert.Equal("Size", result.Variants[0].VariantDimensionValues[0].Name);
        Assert.Equal("Small", result.Variants[0].VariantDimensionValues[0].Value);
        Assert.Equal("Color", result.Variants[0].VariantDimensionValues[1].Name);
        Assert.Equal("Red", result.Variants[0].VariantDimensionValues[1].Value);

        Assert.Equal("Medium", result.Variants[1].Name);
        Assert.Equal("SKU-002", result.Variants[1].Sku);
        Assert.Equal(150, result.Variants[1].Price);
        Assert.Equal(120, result.Variants[1].DiscountPrice);
        Assert.Equal(2, result.Variants[1].VariantDimensionValues.Count);
        Assert.Equal("Size", result.Variants[1].VariantDimensionValues[0].Name);
        Assert.Equal("Medium", result.Variants[1].VariantDimensionValues[0].Value);
        Assert.Equal("Color", result.Variants[1].VariantDimensionValues[1].Name);
        Assert.Equal("Blue", result.Variants[1].VariantDimensionValues[1].Value);
    }
}
