using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.GeminiPrompt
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
    public class MediaEffectPromptCommand
    {
        public List<int> Sentiments { get; set; }
        public int? ViewCount { get; set; }
        public int? LikeCount { get; set; }
        public int? CommentCount { get; set; }
    }
    public class MediaEffectResponse
    {
        public Sentiment MediaEffect { get; set; } = Sentiment.Neutral;
        public string Summary { get; set; } = "";
    }
}
