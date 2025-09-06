using MediatR;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.ViewModel.GeminiPrompt
{
    public class SentimentCommentPromptViewModel
    {
        public List<CommentSentiment> CommentSentiment { get; set; }
        public MediaEffectResponse CommunicationEffectiveness { get; set; }
    }

    public class CommunicationEffectivenessViewModel
    {
        public string MediaEffect { get; set; }
        public string Summary { get; set; }
    }
    public class CommentSentiment
    {
        public Guid Id { get; set; }
        public string Content { get; set; }
        public int ReactionCount { get; set; }
        public Sentiment sentiment { get; set; }
    }
    public class MediaEffectPromptCommand : IRequest<ResponseViewModel>
    {
        public Guid PostId { get; set; }
        public List<int> Sentiments { get; set; }
    }
    public class MediaEffectResponse
    {
        public string Summary { get; set; } = "";
    }
}
