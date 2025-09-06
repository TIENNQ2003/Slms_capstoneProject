using System;
using System.ComponentModel.DataAnnotations;

namespace SLMS.Crawler.ViewModel.Topics
{
    public class UpdateTopicKeywordViewModel
    {
        public Guid? Id { get; set; }
        [Required(ErrorMessage = "Keyword is required")]
        public string Keyword { get; set; }
    }
}