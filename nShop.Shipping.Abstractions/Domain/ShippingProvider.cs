using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nShop.Shipping.Abstractions.Domain
{
    public class ShippingProvider
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsEnable { get; set; }
        public string HandlerType { get; set; } = string.Empty;
        public ICollection<TenantShippingScheme> TenantShippingSchemes { get; set; } = [];
    }
}
