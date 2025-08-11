using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nShop.Shared.Paging
{
    public class PagingRequest
    {
        public int Offset { get; init; }
        public int Limit { get; init; }
    }
}
