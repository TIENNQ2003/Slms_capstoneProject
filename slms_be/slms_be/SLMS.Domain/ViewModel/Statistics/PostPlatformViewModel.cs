using System.Collections.Generic;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class PostPlatformViewModel
    {
        public List<PostPlatform> Data { get; set; }
    }

    public class PostPlatform
    {
        public string Platform { get; set; }
        public int TotalPosts { get; set; }
    }
} 