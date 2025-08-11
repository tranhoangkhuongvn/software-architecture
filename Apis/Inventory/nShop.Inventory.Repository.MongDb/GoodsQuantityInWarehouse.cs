using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nShop.Inventory.Repository.MongDb
{
    internal class GoodsQuantityInWarehouse
    {
        public Guid GoodsId { get; set; }
        public long Quantity { get; set; }
        public Guid WarehouseId { get; set; }
        public Guid TenantId { get; set; }
    }
}
