using System.Collections.Generic;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class CommentSentimentViewModel
    {
        public List<SentimentWithPlatforms> Sentiments { get; set; }
    }

    public class SentimentWithPlatforms
    {
        public string CommentSentimentType { get; set; }
        public int TotalComments { get; set; }
        public List<PlatformCommentCount> Platforms { get; set; }
    }

    public class PlatformCommentCount
    {
        public string Platform { get; set; }
        public int TotalComments { get; set; }
    }
} 