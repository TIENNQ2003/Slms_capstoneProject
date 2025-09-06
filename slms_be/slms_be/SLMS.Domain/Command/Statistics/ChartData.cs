using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Statistics
{
    public class ChartData
    {
        public string Title { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string ChartType { get; set; }

        public string? HtmlContent { get; set; }

    }
}
