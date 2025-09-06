using SLMS.Crawl.ViewModel.CrawlerTiktok.Comment;
using System.Text.Json.Serialization;

namespace SLMS.Crawler.ViewModel.CrawlerTiktok.CommentTiktok
{
    public class TikTokCommentResponse
    {
        [JsonPropertyName("comments")]
        public List<TikTokComment> Comments { get; set; }
        public long Cursor { get; set; }

        [JsonPropertyName("has_more")]
        public int HasMore { get; set; }
    }
}
