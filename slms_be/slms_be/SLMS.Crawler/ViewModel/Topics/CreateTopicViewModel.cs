using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.ViewModel.Topic {
    public class CreateTopicViewModel {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "ObjectIds is required")]
        public List<Guid> ObjectIds { get; set; }

        public List<string> KeywordsList { get; set; }
        public List<CreateTopicSettingViewModel> SettingsList { get; set; }
        public DateTime? CrawlDateFrom { get; set; }
    }
}
