using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    [Table("Topics")]
    public class Topics :EntityBase
    {
        [Required]
        public string Name {  get; set; }
        public Guid UserId { get; set; }
        public DateTime? LastCrawlDate {  get; set; }
        public int  SearchType { get; set; }
        public DateTime?  CrawlDateFrom { get; set; }
        //public bool? IsCrawling { get; set; }
        public StatusCrawling? Status { get; set; }
        public bool? IsAutoCrawler { get; set; }
        public virtual ICollection<TopicSettings> TopicSettings { get; set; }
        public virtual ICollection<Posts> Posts { get; set; }
        public virtual ICollection<TopicObjects> TopicObjects { get; set; }
        public virtual ICollection<TopicKeyWords> TopicKeyWords { get; set; }
        public virtual Users User { get; set; }
        public virtual ICollection<TopicDataUsages> TopicDataUsages { get; set; }
    }
}
