using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Video.VideoTiktokKeyword
{
    public class TikTokSearchItem
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("desc")]
        public string Desc { get; set; }

        [JsonPropertyName("createTime")]
        public long CreateTime { get; set; }

        [JsonPropertyName("author")]
        public TikTokAuthor Author { get; set; }

        [JsonPropertyName("statsV2")]
        public TikTokStatistic Stats { get; set; }
    }
}
