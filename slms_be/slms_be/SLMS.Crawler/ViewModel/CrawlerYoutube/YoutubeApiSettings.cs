using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerYoutube
{
    public class YoutubeApiSettings
    {
        public string ApiKey { get; set; }
        public string BaseUrl { get; set; }
        public RapidApiSettings RapidApi { get; set; }
    }
}
