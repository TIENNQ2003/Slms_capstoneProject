using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ExportPdf
{
    public class ExportReportQuery
    {
        public Guid TopicId { get; set; }
        public DateTime FromDate { get; set; } = DateTime.UtcNow.AddDays(-30);
        public DateTime ToDate { get; set; } = DateTime.UtcNow;
        public List<string> EnabledCharts { get; set; }


    }
}
