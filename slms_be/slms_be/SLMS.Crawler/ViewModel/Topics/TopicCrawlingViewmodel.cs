using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.ViewModel.Topics
{
    public class TopicCrawlingViewmodel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public DateTime? LastCrawlDate { get; set; }
        public int SearchType { get; set; }
        public bool? IsCrawling { get; set; }
        public StatusCrawling? Status { get; set; }
    }
   
}
