using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Comment
{
    public class TikTokCommentItem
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
        public TikTokUser User { get; set; }
    }
}
