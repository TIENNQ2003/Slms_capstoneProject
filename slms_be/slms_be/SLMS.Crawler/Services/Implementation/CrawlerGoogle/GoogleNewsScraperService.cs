using MediatR;
using SLMS.Crawl.ViewModel.CrawlerGoogle;
using SLMS.Crawler.Command.CrawlerGoogle;
using SLMS.Crawler.Service.Interface.CrawlerGoogle;
using SLMS.Crawler.ViewModel.Posts;

namespace SLMS.Crawler.Service.Implementation.CrawlerGoogle
{
    public class GoogleNewsScraperService : IGoogleNewsScraperService
    {
        private readonly IMediator _mediator;

        public GoogleNewsScraperService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<CrawlerGoogleResponse<List<PostViewModel>>> SearchAndScrapeGoogleNewsAsync(SearchGoogleNewsQuery query)
        {
            return await _mediator.Send(query);
        }
    }
}