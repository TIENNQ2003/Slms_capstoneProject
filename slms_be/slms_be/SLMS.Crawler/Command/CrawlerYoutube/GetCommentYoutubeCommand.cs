using MediatR;
using SLMS.Crawl.ViewModel;
using SLMS.Entity.EntityModel;

namespace SLMS.Crawler.Command.CrawlerYoutube
{
    public class GetCommentYoutubeCommand : IRequest<ResponseViewModel>
    {
        public List<Guid> PostIds { get; set; }
        public Platform Platform { get; set; }
        public Guid TopicId { get; set; }
        public String? MaxCommentPerPost { get; set; }
    }
}
