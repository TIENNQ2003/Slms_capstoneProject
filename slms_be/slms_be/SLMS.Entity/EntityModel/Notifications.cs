using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SLMS.Entity.EntityModel
{
    [Table("Notifications")]
    public class Notifications : EntityBase
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public string Message { get; set; }

        public DateTime? SentDate { get; set; }

        public NotificationTypeEnum NotificationType { get; set; }

        public string Link { get; set; }

        public virtual ICollection<NotificationStatus> NotificationStatuses { get; set; }
    }
} 