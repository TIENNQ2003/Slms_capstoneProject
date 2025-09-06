using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerYoutube.Comment
{
    public class CommentYoutubeViewModel
    {
        public string ChannelId { get; set; }
        public string CommentId { get; set; }
        public DateTime PublishedAt { get; set; }
        public string TextDisplay { get; set; }
        public string Author { get; set; }
        public int LikeCount { get; set; }
        public int ReplyCount { get; set; }
        public Sentiment CommentSentimentType { get; set; }
    }
}
