using System.Collections.Generic;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class TopCommentedPostsViewModel
    {
        public List<TopCommentedPost> Data { get; set; }
    }

    public class TopCommentedPost
    {
        public string Title { get; set; }
        public int CommentCount { get; set; }
    }
} 