using SLMS.Entity.EntityBase;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    [Table("Users")]
    public class Users: EntityBase
    {
        [Required]
        [EmailAddress]
        public string Email {  get; set; }
        public string Password { get; set; }
        [Required]
        public string Phone {  get; set; }
        [Required]
        public string FullName { get; set; }
        public string Address {  get; set; }

        public int? MaxCrawlTime {  get; set; }
        public bool? IsFreeTrial {  get; set; }
        public string? ImageUrl { get; set; }
        public bool? IsAdmin { get; set; }
        public virtual ICollection<Topics> Topics { get; set; }
        public virtual ICollection<Objects> Objects { get; set; }

        public AuthProvider Provider { get; set; } = AuthProvider.Local;

        public virtual ICollection<ReportReceiver> ReportReceivers { get; set; }
        public virtual ICollection<NotificationStatus> NotificationStatuses { get; set; }



    }
}
