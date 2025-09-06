using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Video
{
    public class VideoTiktokViewModel
    {
        public string OriginPostId { get; set; }
        public string Title { get; set; }
        //public int CommentCount { get; set; }
        public int ReactionCount { get; set; }
        //public int PlayCount { get; set; }
        //public int ShareCount { get; set; }
        public DateTime PublishDate { get; set; }
        public string OriginUrl { get; set; }
        public string HasMore { get; set; }
        public string Cursor { get; set; }
    }
}
