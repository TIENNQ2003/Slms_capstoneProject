using System.Text.Json.Serialization;

namespace SLMS.Crawler.ViewModel.CrawlerTiktok.CommentTiktok
{
    public class TikTokAvatarThumb
    {
        [JsonPropertyName("url_list")]
        public List<string> UrlList { get; set; }
    }
}
