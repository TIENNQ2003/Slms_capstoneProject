using SLMS.Domain.Command.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.ExportToPdf.Chart
{
    public interface IPdfGenerationService
    {
        byte[] GeneratePdfReport(DateTime fromDate, DateTime toDate, List<ChartData> charts);
    }
}
