using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Reports.EmailReport
{
    public class GetReportReceiverViewModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Email { get; set; }

        // Loại báo cáo
        public bool DailyEnabled { get; set; }
        public string? DailyPolicy { get; set; }

        public bool WeeklyEnabled { get; set; }
        public string? WeeklyPolicy { get; set; }

        public bool CrisisAlertEnabled { get; set; }
        public int? CrisisVolumePercent { get; set; }
        public int? CrisisReachPercent { get; set; }

        public DateTime CreatedAt { get; set; }

        // Thông tin người dùng (nested object)
        public UserDto? User { get; set; }

    }

    public class UserDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
