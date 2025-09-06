using MediatR;
using SLMS.Crawl.ViewModel;
using SLMS.Crawl.ViewModel.CrawlerTiktok.Video;
using SLMS.Crawl.ViewModel.CrawlerYoutube;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Comment;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Video;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Command.CrawlerYoutube
{
    public class GetChannelCommand: IRequest<ResponseViewModel>
    {
        public Guid TopicId { get; set; }
        public Guid? ObjectId { get; set; }
        public DateTime? PublishAfter { get; set; }
        public String? MaxCommentPerPost { get; set; }
        public String? MaxPostPerObject { get; set; }
        public String? MaxPostPerCrawlTopic { get; set; }
    }
}
