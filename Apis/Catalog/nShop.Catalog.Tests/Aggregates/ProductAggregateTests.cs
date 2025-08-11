using nShop.Catalog.Aggregates;
using nShop.Catalog.DomainEvents;

namespace nShop.Catalog.Tests.Aggregates
{
    public class ProductAggregateTests
    {
        [Fact]
        public void Create_ShouldSetPropertiesAndApplyEvent()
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

            // Act
            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);

            // Assert
            Assert.Equal(id, product.ProductId);
            Assert.Equal(tenantId, product.TenantId);
            Assert.Equal(name, product.Name);
            Assert.Equal(description, product.Description);
            Assert.Equal(categoryId, product.CategoryId);
            Assert.Equal(tags, product.Tags);
            Assert.Equal(slug, product.Slug);
            Assert.Equal(images, product.Images);
            Assert.Equal(groups, product.Groups);
            Assert.Equal(0ul, product.Version);
            Assert.Single(product.PendingEvents);
            Assert.IsType<ProductCreatedEvent>(product.PendingEvents.Single());
        }

        [Fact]
        public void Publish_ShouldChangeStateAndApplyEvent()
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

            // Act
            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);
            product.Publish();

            // Assert
            Assert.Equal(ProductStates.Published, product.State);
        }

        [Fact]
        public void Unpublish_ShouldChangeStateAndApplyEvent()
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

            // Act
            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);
            product.Publish();
            product.Unpublish();

            // Assert
            Assert.Equal(ProductStates.Draft, product.State);
        }

        [Fact]
        public void Update_ShouldApplyEventAndSetProperties()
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
            var updatedName = "Updated Product";
            var updatedDescription = "Updated Description";
            var updatedCategoryId = Guid.NewGuid();
            var updatedTags = new string[] { "tag3", "tag4" };
            var updatedSlug = "updated-product";
            var updatedImages = new string[] { "image3", "image4" };
            var updatedGroups = new Guid[] { Guid.NewGuid(), Guid.NewGuid() };

            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);

            // Act
            product.Update(updatedName, updatedDescription, updatedCategoryId, updatedTags, updatedSlug, updatedImages, updatedGroups);

            // Assert
            Assert.Equal(updatedName, product.Name);
            Assert.Equal(updatedDescription, product.Description);
            Assert.Equal(updatedCategoryId, product.CategoryId);
            Assert.Equal(updatedTags, product.Tags);
            Assert.Equal(updatedSlug, product.Slug);
            Assert.Equal(updatedImages, product.Images);
            Assert.Equal(updatedGroups, product.Groups);
            Assert.Equal(2, product.PendingEvents.Count());
            Assert.IsType<ProductCreatedEvent>(product.PendingEvents.First());
            Assert.IsType<ProductUpdatedEvent>(product.PendingEvents.Last());
        }

        [Fact]
        public void AddVariationDimension_ShouldApplyEventAndAddDimension()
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
            var dimensionName = "Size";
            var dimensionDisplayName = "Product Size";
            var dimensionDisplayStyle = VariationDisplayStyles.Color;
            var dimensionValues = new string[] { "Small", "Medium", "Large" };

            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);

            // Act
            product.AddVariationDimension(dimensionName, dimensionDisplayName, dimensionDisplayStyle, dimensionValues);

            // Assert
            Assert.Single(product.VariationDimensions);
            var dimension = product.VariationDimensions.Single();
            Assert.Equal(dimensionName, dimension.Name);
            Assert.Equal(dimensionDisplayName, dimension.DisplayName);
            Assert.Equal(dimensionDisplayStyle, dimension.DisplayStyle);
            Assert.Equal(dimensionValues, dimension.Values);
            Assert.Equal(2, product.PendingEvents.Count());
            Assert.IsType<ProductCreatedEvent>(product.PendingEvents.First());
            Assert.IsType<VariationDimensionAddedEvent>(product.PendingEvents.Last());
        }

        [Fact]
        public void UpdateVariationDimension_ShouldApplyEventAndUpdateDimension()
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
            var dimensionName = "Size";
            var dimensionDisplayName = "Product Size";
            var dimensionDisplayStyle = VariationDisplayStyles.Color;
            var dimensionValues = new string[] { "Small", "Medium", "Large" };
            var updatedDisplayName = "Size";
            var updatedValues = new string[] { "S", "M", "L" };

            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);
            product.AddVariationDimension(dimensionName, dimensionDisplayName, dimensionDisplayStyle, dimensionValues);

            // Act
            product.UpdateVariationDimension(dimensionName, updatedDisplayName);

            // Assert
            Assert.Single(product.VariationDimensions);
            var dimension = product.VariationDimensions.Single();
            Assert.Equal(dimensionName, dimension.Name);
            Assert.Equal(updatedDisplayName, dimension.DisplayName);
            Assert.Equal(dimensionDisplayStyle, dimension.DisplayStyle);
            Assert.Equal(dimensionValues, dimension.Values);
        }

        [Fact]
        public void CreateVariant_ShouldHaveNewVariant()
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

            var dimensionName = "Size";
            var dimensionDisplayName = "Product Size";
            var dimensionDisplayStyle = VariationDisplayStyles.Color;
            var dimensionValues = new string[] { "Small", "Medium", "Large" };

            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);
            product.AddVariationDimension(dimensionName, dimensionDisplayName, dimensionDisplayStyle, dimensionValues);

            //Act
            product.AddVariant(Guid.NewGuid(), "Small", "SKU-001", 100, 90, new[] { new VariantDimensionValue { Name = "Size", Value = "Small" } }, false);
            product.AddVariant(Guid.NewGuid(), "Medium", "SKU-002", 150, 120, new[] { new VariantDimensionValue { Name = "Size", Value = "Medium" } }, false);

            // Assert
            Assert.Equal(2, product.Variants.Count);
            var variant = product.Variants[0];
            Assert.Equal("Small", variant.Name);
            Assert.Equal("SKU-001", variant.Sku);
            Assert.Equal(100, variant.Price);
            Assert.Equal(90, variant.DiscountPrice);
            Assert.Single(variant.VariantDimensionValues);
            Assert.Equal("Size", variant.VariantDimensionValues[0].Name);
            Assert.Equal("Small", variant.VariantDimensionValues[0].Value);

            variant = product.Variants[1];
            Assert.Equal("Medium", variant.Name);
            Assert.Equal("SKU-002", variant.Sku);
            Assert.Equal(150, variant.Price);
            Assert.Equal(120, variant.DiscountPrice);
            Assert.Single(variant.VariantDimensionValues);
            Assert.Equal("Size", variant.VariantDimensionValues[0].Name);
            Assert.Equal("Medium", variant.VariantDimensionValues[0].Value);
        }

        [Fact]
        public void CreateVariant_WithNonExistingDimension_ShouldThrowException()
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

            var dimensionName = "Size";
            var dimensionDisplayName = "Product Size";
            var dimensionDisplayStyle = VariationDisplayStyles.Color;
            var dimensionValues = new string[] { "Small", "Medium", "Large" };

            var product = Product.Create(id, tenantId, name, description, categoryId, tags, slug, images, groups);
            product.AddVariationDimension(dimensionName, dimensionDisplayName, dimensionDisplayStyle, dimensionValues);
            product.AddVariant(Guid.NewGuid(), "Small Variant", "SKU-001", 100, 90, new[] { new VariantDimensionValue { Name = "Size", Value = "Small" } }, false);
            product.AddVariant(Guid.NewGuid(), "Medium Variant", "SKU-002", 150, 120, new[] { new VariantDimensionValue { Name = "Size", Value = "Medium" } }, false);

            //Act
            try
            {
                product.AddVariant(Guid.NewGuid(), "Wrong data", "SKU-003", 150, 120, new[] { new VariantDimensionValue { Name = "Color", Value = "#ff0000" } }, false);

                Assert.Fail("Should have thrown exception");
            }
            catch (InvalidOperationException ex)
            {
                // Assert
                Assert.Equal("Dimension value not provided for Size", ex.Message);
            }
        }
    }
}
