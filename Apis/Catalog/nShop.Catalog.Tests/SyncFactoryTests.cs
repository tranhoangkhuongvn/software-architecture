using nShop.Catalog.Aggregates;
using nShop.Catalog.Client.Abstractions.Dtos;
using nShop.Catalog.DomainEvents;

namespace nShop.Catalog.Tests
{
    public class SyncTests : IClassFixture<SyncFactoryContainers>
    {
        private readonly SyncFactoryContainers syncContainers;

        public SyncTests(SyncFactoryContainers syncContainers)
        {
            this.syncContainers = syncContainers;
        }

        [Fact]
        public async Task Create_Product_Test()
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

            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);
            product.AddVariationDimension(dimensionName1, dimensionDisplayName1, dimensionDisplayStyle1, dimensionValues1);
            product.AddVariationDimension(dimensionName2, dimensionDisplayName2, dimensionDisplayStyle2, dimensionValues2);

            product.AddVariant(Guid.NewGuid(), "Small", "SKU-001", 100, 90, [new() { Name = "Size", Value = "Small" }, new() { Name = "Color", Value = "Red" }], false);
            product.AddVariant(Guid.NewGuid(), "Medium", "SKU-002", 150, 120, [new() { Name = "Size", Value = "Medium" }, new() { Name = "Color", Value = "Blue" }], false);

            //Act
            var handler = syncContainers.SyncFactory.GetSyncEventHandler();
            foreach (var evt in product.PendingEvents)
            {
                await handler.HandleAsync((ICatalogEvent)evt);
            }
            var reader = syncContainers.SyncFactory.GetReader<ProductDto>();
            var productDto = await reader.FindByIdAsync(id);

            // Assert
            Assert.NotNull(productDto);
            Assert.Equal(id, productDto!.Id);
            Assert.Equal(name, productDto!.Name);
            Assert.Equal(description, productDto!.Description);
            Assert.Equal(categoryId, productDto!.CategoryId);
            Assert.Equal(tags, productDto!.Tags);
            Assert.Equal(slug, productDto!.Slug);
            Assert.Equal(images, productDto!.Images);
            Assert.Equal(groups, productDto!.Groups);
            Assert.Equal(2, productDto!.VariationDimensions.Count);

            Assert.Equal(2, productDto!.Variants.Count);
            Assert.Equal(product.Variants.First().Id, productDto!.Variants.First().Id);
            Assert.Equal("Small", productDto!.Variants.First().Name);
            Assert.Equal("SKU-001", productDto!.Variants.First().Sku);
            Assert.Equal(100, productDto!.Variants.First().Price);
            Assert.Equal(90, productDto!.Variants.First().DiscountPrice);
            Assert.Equal(2, productDto!.Variants.First().DimensionValues.Count);
            Assert.Equal("Size", productDto!.Variants.First().DimensionValues.First().Name);
            Assert.Equal("Small", productDto!.Variants.First().DimensionValues.First().Value);
            Assert.Equal("Color", productDto!.Variants.First().DimensionValues.Last().Name);
            Assert.Equal("Red", productDto!.Variants.First().DimensionValues.Last().Value);
        }

        [Fact]
        public async Task Update_Variant_Price_Test()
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

            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);
            product.AddVariationDimension(dimensionName1, dimensionDisplayName1, dimensionDisplayStyle1, dimensionValues1);
            product.AddVariationDimension(dimensionName2, dimensionDisplayName2, dimensionDisplayStyle2, dimensionValues2);

            product.AddVariant(Guid.NewGuid(), "Small", "SKU-001", 100, 90, [new() { Name = "Size", Value = "Small" }, new() { Name = "Color", Value = "Red" }], false);
            product.AddVariant(Guid.NewGuid(), "Medium", "SKU-002", 150, 120, [new() { Name = "Size", Value = "Medium" }, new() { Name = "Color", Value = "Blue" }], false);

            //Act
            var handler = syncContainers.SyncFactory.GetSyncEventHandler();
            foreach (var evt in product.PendingEvents)
            {
                await handler.HandleAsync((ICatalogEvent)evt);
            }

            product.ResetEvents();
            product.UpdateVariantPrice(product.Variants.First().Id, 999, 888);
            foreach (var evt in product.PendingEvents)
            {
                await handler.HandleAsync((ICatalogEvent)evt);
            }

            var reader = syncContainers.SyncFactory.GetReader<ProductDto>();
            var productDto = await reader.FindByIdAsync(id);

            // Assert
            Assert.NotNull(productDto);
            Assert.Equal(id, productDto!.Id);
            Assert.Equal(name, productDto!.Name);
            Assert.Equal(description, productDto!.Description);
            Assert.Equal(categoryId, productDto!.CategoryId);
            Assert.Equal(tags, productDto!.Tags);
            Assert.Equal(slug, productDto!.Slug);
            Assert.Equal(images, productDto!.Images);
            Assert.Equal(groups, productDto!.Groups);
            Assert.Equal(2, productDto!.VariationDimensions.Count);

            Assert.Equal(2, productDto!.Variants.Count);
            Assert.Equal(999, productDto!.Variants.First().Price);
            Assert.Equal(888, productDto!.Variants.First().DiscountPrice);
        }
    }
}
