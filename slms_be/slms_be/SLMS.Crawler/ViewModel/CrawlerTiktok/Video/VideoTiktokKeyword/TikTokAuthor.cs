using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Video.VideoTiktokKeyword
{
    public class TikTokAuthor
    {
        [JsonPropertyName("uniqueId")]
        public string UniqueId { get; set; }
        public string AvatarThumb { get; set; }
    }
}
