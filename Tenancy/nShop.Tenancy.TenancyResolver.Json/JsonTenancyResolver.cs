using nShop.Tenancy.Abstractions;
using nShop.Tenancy.Abstractions.TenantResolver;
using System.Text.Json;

namespace nShop.Tenancy.TenancyResolver.Json
{
    public class JsonTenancyResolver : InMemoryTenantResolver
    {
        public JsonTenancyResolver(string jsonFile, IHostNameMatcher hostNameMatcher): base(hostNameMatcher) {
            var json = File.ReadAllText(jsonFile);
            var tenantList = JsonSerializer.Deserialize<List<TenantItem>>(json) ?? [];
            foreach (var tenant in tenantList)
            {
                foreach (var pattern in tenant.HostNamePatterns)
                {
                    tenants.TryAdd(pattern, tenant.Id);
                }
            }
        }

        public class TenantItem
        {
            public Guid Id { get; set; } = Guid.Empty;
            public string[] HostNamePatterns { get; set; } = [];
        }
    }
}
