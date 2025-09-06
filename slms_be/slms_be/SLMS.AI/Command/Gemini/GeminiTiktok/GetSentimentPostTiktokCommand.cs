using MediatR;
using SLMS.AI.ViewModel;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Command.Gemini.GeminiTiktok
{
    public class GetSentimentPostTiktokCommand : IRequest<ResponseViewModel>
    {
        public List<PostPromptCommand.PostPromptCommand> ListPostPromptCommand { get;set;}
        public Guid TopicId { get; set; }
    }
}
