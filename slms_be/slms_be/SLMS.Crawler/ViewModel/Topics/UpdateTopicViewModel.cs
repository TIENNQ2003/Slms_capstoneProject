using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using SLMS.Crawler.ViewModel.Topics;

namespace SLMS.Crawler.ViewModel.Topic
{
    public class UpdateTopicViewModel
    {
        [Required(ErrorMessage = "Id is required")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        public List<Guid> ObjectIds { get; set; }
        public List<string> KeywordsList { get; set; }
        public List<TopicSettingViewModel> SettingsList { get; set; }
        public DateTime? CrawlDateFrom { get; set; }
    }
} 