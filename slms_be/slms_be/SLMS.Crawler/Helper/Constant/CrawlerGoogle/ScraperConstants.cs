namespace SLMS.Crawler.Helper.Constant.CrawlerGoogle
{
    public static class ScraperConstants
    {
        public static class Retry
        {
            public const int MaxRetries = 3;
        }

        public static class ChromeDriver
        {
            public const int MinPort = 9000;
            public const int MaxPort = 9100;
        }

        public static class Timeouts
        {
            public const int PageLoadTimeout = 30;
            public const int ImplicitWait = 10; 
            public const int DefaultWaitTime = 5; 
        }

        public static class Delays
        {
            public const int StandardDelay = 1000;
            public const int MinRandomDelay = 500; 
            public const int MaxRandomDelay = 2000;
        }
    }
} 