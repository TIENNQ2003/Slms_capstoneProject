using System.Collections.Generic;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class TopTopicsByInteractionViewModel
    {
        public List<TopTopicByInteraction> Data { get; set; }
    }

    public class TopTopicByInteraction
    {
        public string TopicName { get; set; }
        public int ReactionCount { get; set; }
        public int CommentCount { get; set; }
        public int ReshareCount { get; set; }
        public int TotalInteraction { get; set; }
    }
} 