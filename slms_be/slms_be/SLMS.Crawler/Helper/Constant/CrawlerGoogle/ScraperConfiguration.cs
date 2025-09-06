namespace SLMS.Crawler.Helper.Constant.CrawlerGoogle
{
    public class ScraperConfiguration
    {
        public PopupSelectors PopupSelectors { get; set; } = new();
        public LoadMoreSelectors LoadMoreSelectors { get; set; } = new();
        public int MaxConcurrentScrapes { get; set; } = 5;
        public int DefaultScrapeWaitTimeSeconds { get; set; } = 5;
    }

    public class PopupSelectors {
        public List<string> DefaultSelectors { get; set; } = new()
        {
            ".modal-close",
            ".popup-close",
            ".close-button",
            "[class*='close']",
            "[class*='modal'][class*='close']"
        };
    }

    public class LoadMoreSelectors {
        public List<string> DefaultSelectors { get; set; } = new()
        {
            ".load-more",
            ".view-more",
            ".show-more",
            ".more",
            ".pagination-next"
        };
    }
} 