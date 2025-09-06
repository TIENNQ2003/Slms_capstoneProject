using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawl.ViewModel.CrawlerTiktok.Comment
{
    public class CommentTiktokViewModel
    {
        public string AwemeId { get; set; }
        public string CommentId { get; set; }
        public string CommentText { get; set; }
        public string UserNickname { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
