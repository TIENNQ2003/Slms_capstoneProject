using System;
using System.ComponentModel.DataAnnotations;

namespace SLMS.Domain.ViewModel.Topic
{
    public class CreateTopicSettingViewModel
    {
        [Required(ErrorMessage = "CrawlTime is required")]
        public TimeSpan CrawlTime { get; set; }
    }
} 