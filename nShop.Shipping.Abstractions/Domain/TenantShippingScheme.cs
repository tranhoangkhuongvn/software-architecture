using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nShop.Shipping.Abstractions.Domain
{
    public class TenantShippingScheme
    {
        public Guid Id { get; set; }
        public string ShippingProviderId { get; set; } = string.Empty;
        public Guid TenantId { get; set; }
        public bool IsEnable { get; set; }
        public string Options { get; set; } = string.Empty;
        public ShippingProvider ShippingProvider { get; set; } = default!;

    }
}
