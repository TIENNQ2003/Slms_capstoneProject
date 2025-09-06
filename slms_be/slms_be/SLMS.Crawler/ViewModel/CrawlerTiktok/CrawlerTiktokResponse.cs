using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok
{
    public class CrawlerTiktokResponse<T>
    {
        public List<T> Items { get; set; }
    }
}
