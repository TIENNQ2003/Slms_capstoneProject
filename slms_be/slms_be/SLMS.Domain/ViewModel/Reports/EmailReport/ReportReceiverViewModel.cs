using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Reports.EmailReport
{
    public class ReportReceiverViewModel
    {
        public string Email { get; set; }
        public bool DailyEnabled { get; set; }
        public string DailyPolicy { get; set; }
        public bool WeeklyEnabled { get; set; }
        public string WeeklyPolicy { get; set; }
        public bool CrisisAlertEnabled { get; set; }
        public int CrisisVolumePercent { get; set; }
        public int CrisisReachPercent { get; set; }
    }
}
