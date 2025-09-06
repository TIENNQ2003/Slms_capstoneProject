using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel
{
    public class ResponseViewModel
    {
        public string StatusCode { get; set; }
        public string Message { get; set; }
        public Object Data { get; set; }
    }
}
