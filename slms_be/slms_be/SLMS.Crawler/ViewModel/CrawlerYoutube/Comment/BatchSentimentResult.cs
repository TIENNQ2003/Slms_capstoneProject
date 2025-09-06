namespace SLMS.Crawler.ViewModel.CrawlerYoutube.Comment
{
    public class BatchSentimentResult
    {
        public Guid PostId { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }
        public bool IsApiExceeded { get; set; }
    }
}
