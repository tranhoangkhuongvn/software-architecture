using AutoMapper;

namespace nShop.Inventory.Tests.MapperTests
{
    public class AutoMapperTests
    {
        [Fact]
        public void CreateValidMappingConfiguration()
        {
            var configuration = new MapperConfiguration(cfg => cfg.AddMaps(typeof(Program).Assembly));

            configuration.AssertConfigurationIsValid();
        }
    }
}
