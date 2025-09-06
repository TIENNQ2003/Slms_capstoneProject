using SLMS.Crawler.Command.GeminiPrompt;

namespace SLMS.Crawler.ViewModel.CrawlerYoutube.Comment
{
    public class BatchPostData
    {
        public Guid PostId { get; set; }
        public string Content { get; set; }
        public int CommentCount { get; set; }
        public int LikeCount { get; set; }
        public int ViewCount { get; set; }
        public Dictionary<Guid, PromptComment> CommentMap { get; set; }
    }
}
