using MediatR;
using SLMS.Crawl.ViewModel;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawl.ViewModel.CrawlerTiktok.Comment;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Command.CrawlerTiktok
{
    public class GetCommentTiktokCommand : IRequest<ResponseViewModel>
    {
        public List<Guid> PostIds { get; set; }
        public Platform Platform { get; set; }
        public Guid TopicId { get; set; }
        public String? MaxCommentPerPost { get; set; }
    }
}
