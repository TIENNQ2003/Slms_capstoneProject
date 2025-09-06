namespace SLMS.Crawler.Helper.Constant.CrawlerGoogle
{
    public static class GoogleScraperConstants
    {
        public static class ChromeDriverConstants
        {
            public const int MinPort = 50000;
            public const int MaxPort = 60000;
        }

        public static class DelaysConstants
        {
            public const int MinRandomDelay = 1000;
            public const int MaxRandomDelay = 3000;
            public const int StandardDelay = 2000;
            public const int ShortDelay = 500;
            public const int LongDelay = 5000;
        }

        public static class TimeoutsConstants
        {
            public const int PageLoadTimeout = 90;
            public const int ImplicitWait = 30;
            public const int DefaultWaitTime = 10;
        }

        public static class RetryConstants
        {
            public const int MaxRetries = 3;
        }
    }
} 