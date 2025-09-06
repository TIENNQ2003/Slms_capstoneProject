using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Video
{
    public class AwemeStatistics
    {
        [JsonPropertyName("comment_count")]
        public int CommentCount { get; set; }

        [JsonPropertyName("digg_count")]
        public int DiggCount { get; set; }

        [JsonPropertyName("play_count")]
        public int PlayCount { get; set; }

        [JsonPropertyName("share_count")]
        public int ShareCount { get; set; }
    }
}
