using MediatR;
using SLMS.Crawl.ViewModel.CrawlerGoogle;
using System.Collections.Generic;

namespace SLMS.Crawler.Command.CrawlerGoogle
{
    public class GetGoogleNewsCommand : IRequest<List<NewsArticleOutputDto>>
    {
        public string Query { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string? Site { get; set; }
    }
} 