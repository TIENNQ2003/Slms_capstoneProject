using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Video
{
    public class Aweme
    {
        [JsonPropertyName("aweme_id")]
        public string AwemeId { get; set; }

        [JsonPropertyName("desc")]
        public string Desc { get; set; }

        [JsonPropertyName("create_time")]
        public long CreateTime { get; set; }

        [JsonPropertyName("share_url")]
        public string ShareUrl { get; set; }

        [JsonPropertyName("statistics")]
        public AwemeStatistics Statistics { get; set; }
        
    }
}
