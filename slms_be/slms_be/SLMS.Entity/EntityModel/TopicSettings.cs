using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    public class TopicSettings :EntityBase
    {
        [Required]
        public Guid TopicId { get; set; }
        public TimeSpan CrawlTime {  get; set; }
        public TimeSpan LastCrawlTime {  get; set; }
        public DateTime LastCrawlDateTime {  get; set; }
        public virtual Topics Topic { get; set; }

    }
}
