namespace SLMS.Crawler.ViewModel.Email {
    public class NegativeSentimentAlertViewModel {
        public Guid TopicId { get; set; }
        public string? TopicName { get; set; }
        public Guid UserId { get; set; }
        public int NegativePostCount { get; set; }
        public DateTime? LastCrawlDate { get; set; }
    }
}
