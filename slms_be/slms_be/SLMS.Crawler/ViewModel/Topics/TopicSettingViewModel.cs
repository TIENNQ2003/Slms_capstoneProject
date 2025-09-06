using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.ViewModel.Topics
{
    public class TopicSettingViewModel
    {
        public Guid? Id { get; set; }
        [Required(ErrorMessage = "CrawlTime is required")]
        public TimeSpan CrawlTime { get; set; }
        public TimeSpan LastCrawlTime { get; set; }
    }
}

