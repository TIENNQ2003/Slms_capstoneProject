using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerYoutube.Video
{
    public class VideoYoutubeViewModel
    {
        public string ChannelId { get; set; }
        public string VideoId { get; set; }
        public string Link { get; set; }
        public string AuthorImageUrl { get; set; }
        public int CommentCount { get; set; }
        public int ReactionCount { get; set; }
        public int ViewCount { get; set; }
        public DateTime PublishedAt { get; set; }
        public string Title { get; set; }
        public string Summarize { get; set; }
        public MediaEffect? MediaEffectType { get; set; }
        public Sentiment? Sentiment { get; set;}
        public string? MediaEffectSummary { get; set; }
    }
}
