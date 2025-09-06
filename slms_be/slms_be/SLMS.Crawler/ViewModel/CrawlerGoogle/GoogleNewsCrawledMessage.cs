namespace SLMS.Crawler.ViewModel.CrawlerGoogle {
    public class GoogleNewsCrawledMessage {
        public Guid Id { get; set; }
        public string RawContent { get; set; }
        public Guid TopicId { get; set; }
    }
}
