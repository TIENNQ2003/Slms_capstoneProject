using SLMS.Crawler.ViewModel.Posts;
using System.Threading.Tasks;
using SLMS.Crawl.ViewModel.CrawlerGoogle;
using SLMS.Crawler.Command.CrawlerGoogle;

namespace SLMS.Crawler.Service.Interface.CrawlerGoogle
{
    public interface IGoogleNewsScraperService
    {
        Task<CrawlerGoogleResponse<List<PostViewModel>>> SearchAndScrapeGoogleNewsAsync(SearchGoogleNewsQuery query);
    }
} 