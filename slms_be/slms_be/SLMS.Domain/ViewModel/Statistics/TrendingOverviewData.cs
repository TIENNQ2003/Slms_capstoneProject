using Newtonsoft.Json;
using SLMS.Domain.Command.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Statistics
{
    public class TrendingOverviewData
    {
        [JsonProperty("hashtags")]
        public List<HashtagItem> Hashtags { get; set; }

        [JsonProperty("links")]
        public List<LinkItem> Links { get; set; }

        [JsonProperty("sites")]
        public List<SiteItem> Sites { get; set; }
    }

    public class HashtagItem
    {
        [JsonProperty("hashtag")]
        public string Hashtag { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }
    }

    public class LinkItem
    {
        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }
    }

    public class SiteItem
    {
        [JsonProperty("host")]
        public string Host { get; set; }

        [JsonProperty("count")]
        public int Count { get; set; }
    }
}
