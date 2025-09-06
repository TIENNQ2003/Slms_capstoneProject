using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class TopObjectsByPostsViewModel
    {
        public List<TopObjectByPosts> Data { get; set; }
    }

    public class TopObjectByPosts
    {
        public Guid ObjectId {get; set; }
        public string ObjectName { get; set; }
        public string ObjectPlatform { get; set; }
        public string ObjectType { get; set; }
        public int TotalPosts { get; set; }
    }
} 