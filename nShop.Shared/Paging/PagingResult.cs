using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nShop.Shared.Paging
{
    public class PagingResult<TModel> where TModel : class
    {
        public IReadOnlyCollection<TModel> Items { get; init; } = [];
    }
}
