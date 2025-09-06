using SLMS.Crawl.ViewModel.CrawlerTiktok.Comment;
using System.Text.Json.Serialization;

namespace SLMS.Crawler.ViewModel.CrawlerTiktok.CommentTiktok
{
    public class TikTokComment
    {
        [JsonPropertyName("aweme_id")]
        public string AwemeId { get; set; }

        [JsonPropertyName("cid")]
        public string CommentId { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("create_time")]
        public long CreateTime { get; set; }
        [JsonPropertyName("reply_comment_total")]
        public int ReplyCount { get; set; }
        [JsonPropertyName("digg_count")]
        public int ReactionCount { get; set; }

        [JsonPropertyName("user")]
        public TikTokUserComment User { get; set; }
    }
}
