using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Video
{
    public class TikTokData
    {
        [JsonPropertyName("aweme_list")]
        public List<Aweme> AwemeList { get; set; }

        [JsonPropertyName("has_more")]
        public int HasMore { get; set; }

        [JsonPropertyName("max_cursor")]
        public long MaxCursor { get; set; }
    }
}
