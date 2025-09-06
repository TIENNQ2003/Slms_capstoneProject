using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Topic;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Topic
{
    public class CreateTopicCommand : IRequest<ResponseViewModel>
    {
        public string Name { get; set; }
        public List<Guid> ObjectIds { get; set; }
        public List<string> KeywordsList { get; set; }
        public List<CreateTopicSettingViewModel> SettingsList { get; set; }
        public int SearchType { get; set; }
        public DateTime? CrawlDateFrom { get; set; }
        public bool? IsAutoCrawler { get; set; } = false;
    }
} 