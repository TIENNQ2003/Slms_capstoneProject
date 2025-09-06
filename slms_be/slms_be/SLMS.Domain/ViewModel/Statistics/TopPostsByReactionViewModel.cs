using SLMS.Entity.EntityModel;
using System.Collections.Generic;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class TopPostsByReactionViewModel
    {
        public List<TopPostByReaction> Data { get; set; }
    }

    public class ReactionDetail
    {
        public int love {  get; set; }

        public int sad { get; set; }

        public int wow { get; set; }

        public int angry { get; set; }

        public int care { get; set; }

        public int like {  get; set; }
        public int haha { get; set; }

    }

    public class TopPostByReaction
    {
        public string Title { get; set; }

        public string? Content {  get; set; }
        public string ObjectName { get; set; }
        public string PostPlatform { get; set; }
        public string ObjectType { get; set; }
        public int ReactionCount { get; set; }

        public int? ViewCount { get; set; }
        public string? ReactionDetail { get; set; }
        public string? MediaEffectSummary { get; set; }

        public Sentiment? SentimentType { get; set; }

        public MediaEffect? MediaEffectType { get; set; }
        public MediaCrisis? MediaCrisisType { get; set; }
        public string? OriginUrl {  get; set; }
        public DateTime? PublishDate { get; set; }
        public int CommentCount { get; set; }
    }
} 