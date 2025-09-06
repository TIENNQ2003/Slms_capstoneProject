using MediatR;
using SLMS.Crawl.ViewModel;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawl.ViewModel.CrawlerTiktok.Video;
using SLMS.Crawler.ViewModel.Posts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Command.CrawlerTiktok
{
    public class GetVieoBykeywordCommand : IRequest<ResponseViewModel>
    {
        public Guid TopicId { get; set; }
        public DateTime? PublishDateAfter { get; set; }
        public String? MaxCommentPerPost { get; set; }
        public String? MaxPostPerObject { get; set; }
        public String? MaxPostPerCrawlTopic { get; set; }


    }
}
