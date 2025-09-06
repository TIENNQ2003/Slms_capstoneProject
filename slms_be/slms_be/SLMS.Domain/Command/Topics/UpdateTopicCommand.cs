using MediatR;
using SLMS.Domain.ViewModel.Topics;
using System;
using System.Collections.Generic;

namespace SLMS.Domain.Command.Topic
{
    public class UpdateTopicCommand : IRequest<SLMS.Domain.ViewModel.ResponseViewModel>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<Guid> ObjectIds { get; set; }
        public List<UpdateTopicKeywordViewModel> KeywordsList { get; set; }
        public List<TopicSettingViewModel> SettingsList { get; set; }
        public int SearchType { get; set; }
        public DateTime? CrawlDateFrom { get; set; }
        public bool? IsAutoCrawler { get; set; } = false;
    }
} 