using MediatR;
using SLMS.Crawl.ViewModel;
using SLMS.Crawler.Command.PostPromptCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Command.Gemini
{
    public class GetSentimentPostCommand 
    {
        public List<PostPromptCommand.PostPromptCommand> ListPostPromptCommand { get;set;}
        public Guid TopicId { get; set; }
    }
}
