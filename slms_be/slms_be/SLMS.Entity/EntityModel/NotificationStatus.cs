using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SLMS.Entity.EntityModel
{
    [Table("NotificationStatus")]
    public class NotificationStatus : EntityBase
    {
        [Required]
        public Guid UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual Users User { get; set; }

        [Required]
        public Guid NotificationId { get; set; }
        [ForeignKey("NotificationId")]
        public virtual Notifications Notification { get; set; }

        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }
    }
} 