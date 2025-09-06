using MediatR;
using SLMS.Crawl.ViewModel.CrawlerGoogle;
using SLMS.Crawler.ViewModel.Posts;
using System;

namespace SLMS.Crawler.Command.CrawlerGoogle
{
    public class SearchGoogleNewsQuery : IRequest<CrawlerGoogleResponse<List<PostViewModel>>>
    {
        public string Query { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Site { get; set; }
        public string Gl { get; set; } = "VN";
        public string Hl { get; set; } = "vi";
        public int Start { get; set; } = 0;
        public int Num { get; set; } = 10;
        public Guid TopicId { get; set; }
        public Guid? ObjectId { get; set; }
        public DateTime? PublishedDateAfter { get; set; }
        public string? MaxPostPerObject { get; set; }
        public string? MaxPostPerCrawlTopic { get; set; }
    }
} 