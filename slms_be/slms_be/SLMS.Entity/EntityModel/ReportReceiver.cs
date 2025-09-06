using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    [Table("ReportReceiver")]
    public class ReportReceiver : EntityBase
    {
        public Guid UserId { get; set; }
        public string Email { get; set; }

        // Loại báo cáo

        public DateTime? FromDate { get; set; } 

        public DateTime? ToDate { get; set; } 
        public Guid? PreferredTopicId { get; set; } 

        public bool DailyEnabled { get; set; }
        public string? DailyPolicy { get; set; } // "noEmpty" hoặc "sendAnyway"

        public bool WeeklyEnabled { get; set; }
        public string? WeeklyPolicy { get; set; }

        public bool CrisisAlertEnabled { get; set; }
        public int? CrisisVolumePercent { get; set; }
        public int? CrisisReachPercent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Users? User {  get; set; }

    }
}
