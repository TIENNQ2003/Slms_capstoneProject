using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.ViewModel.Notifications
{
    public class NotificationKafka
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Message { get; set; }
        public string MessageCode { get; set; }
        public DateTime? SentDate { get; set; }
        public NotificationTypeEnum NotificationType { get; set; }
        public string Link { get; set; }
        public List<Guid> UserIds { get; set; }
        public object Data { get; set; }
    }
}
