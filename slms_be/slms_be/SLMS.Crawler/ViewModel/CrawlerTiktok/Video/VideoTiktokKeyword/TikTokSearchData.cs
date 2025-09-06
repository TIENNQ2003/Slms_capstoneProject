using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Video.VideoTiktokKeyword
{
    public class TikTokSearchData
    {
         [JsonPropertyName("item_list")]
        public List<TikTokSearchItem> ItemList { get; set; }
        [JsonPropertyName("has_more")]
        public int HasMore { get; set; }

        [JsonPropertyName("cursor")]
        public long Cursor { get; set; }
    }
}
