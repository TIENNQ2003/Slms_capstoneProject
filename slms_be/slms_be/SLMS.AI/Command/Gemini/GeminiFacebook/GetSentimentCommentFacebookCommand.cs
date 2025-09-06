using MediatR;
using SLMS.AI.Command.GeminiPrompt;
using SLMS.AI.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Command.Gemini.GeminiFacebook
{
    public class GetSentimentCommentFacebookCommand :IRequest<ResponseViewModel>
    {
        public Guid PostId { get; set; }
        public string? Content { get; set; }
        public int? ViewCount { get; set; }
        public int? LikeCount { get; set; }
        public int? CommentCount { get; set; }
        public Dictionary<Guid, PromptComment> CommentMap { get; set; }
        public Guid TopicId { get; set; }
    }
}
