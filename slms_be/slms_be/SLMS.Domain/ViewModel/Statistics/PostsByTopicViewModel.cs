using System.Collections.Generic;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class PostsByTopicViewModel
    {
        public List<TopicWithPlatforms> Topics { get; set; }
    }

    public class TopicWithPlatforms
    {
        public string TopicName { get; set; }
        public int TotalPostCount { get; set; }
        public List<PlatformPostCount> Platforms { get; set; }
    }

    public class PlatformPostCount
    {
        public string Platform { get; set; }
        public int PostCount { get; set; }
    }
} 