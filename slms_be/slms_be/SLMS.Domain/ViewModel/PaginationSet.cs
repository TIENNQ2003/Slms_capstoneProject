using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel
{
    public class PaginationSet<T>
    {
        public int PageIndex { set; get; }
        public int Count { set; get; }
        public int TotalPages { set; get; }
        public int TotalCount { set; get; }
        public List<T> Items { set; get; }
    }
}
