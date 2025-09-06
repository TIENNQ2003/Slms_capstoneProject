using System.Text.Json.Serialization;

namespace SLMS.Crawler.ViewModel.CrawlerTiktok.CommentTiktok
{
    public class TikTokUserComment
    {
        [JsonPropertyName("nickname")]
        public string Nickname { get; set; }

        [JsonPropertyName("sec_uid")]
        public string SecUid { get; set; }

        [JsonPropertyName("uid")]
        public string Uid { get; set; }

        [JsonPropertyName("unique_id")]
        public string UniqueId { get; set; }

        [JsonPropertyName("avatar_thumb")]
        public TikTokAvatarThumb AvatarThumb { get; set; }
    }
}
