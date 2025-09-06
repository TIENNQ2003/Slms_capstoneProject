using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Video.VideoTiktokKeyword
{
    public class TikTokStatistic
    {
        [JsonPropertyName("diggCount")]
        public string DiggCount { get; set; }

        [JsonPropertyName("commentCount")]
        public string CommentCount { get; set; }
        [JsonPropertyName("playCount")]
        public string PlayCount { get; set; }

        [JsonPropertyName("shareCount")]
        public string ShareCount { get; set; }
    }
}
