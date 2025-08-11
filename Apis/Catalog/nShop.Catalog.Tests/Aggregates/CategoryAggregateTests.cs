using nShop.Catalog.Aggregates;
using nShop.TestCore;

namespace nShop.Catalog.Tests.Aggregates
{
    public class CategoryAggregateTests
    {
        [Fact]
        public async Task Create_Category()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var parentId = Guid.NewGuid();
            var tenantId = Guid.NewGuid();
            var name = "Category 1";
            var slug = "category-1";
            var category = Category.Create(categoryId, tenantId, parentId, name, slug);

            var eventRepository = new InMemoryEventRepository();
            // Act
            await eventRepository.AddAsync(categoryId, category);

            var foundCategory = await eventRepository.FindAsync<Category>(categoryId);
            // Assert
            Assert.NotNull(foundCategory);
            Assert.Equal(categoryId, foundCategory!.Id);
            Assert.Equal(parentId, foundCategory!.ParentId);
            Assert.Equal(name, foundCategory!.Name);
            Assert.Equal(slug, foundCategory!.Slug);
        }

        [Fact]
        public async Task Update_Category_Should_Apply_Category()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var parentId = Guid.NewGuid();
            var tenantId = Guid.NewGuid();
            var name = "Category 1";
            var slug = "category-1";
            var category = Category.Create(categoryId, tenantId, parentId, name, slug);

            var eventRepository = new InMemoryEventRepository();
            await eventRepository.AddAsync(categoryId, category);

            var updatedName = "Updated Category 1";
            var updatedSlug = "updated-category-1";
            var updatedParentId = Guid.NewGuid();

            // Act
            category.Update(updatedName, updatedSlug, updatedParentId);
            await eventRepository.UpdateAsync(categoryId, category);

            var updatedCategory = await eventRepository.FindAsync<Category>(categoryId);

            // Assert
            Assert.NotNull(updatedCategory);
            Assert.Equal(categoryId, updatedCategory!.Id);
            Assert.Equal(updatedParentId, updatedCategory!.ParentId);
            Assert.Equal(updatedName, updatedCategory!.Name);
            Assert.Equal(updatedSlug, updatedCategory!.Slug);
        }
    }
}
