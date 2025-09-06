namespace SLMS.Crawler.ViewModel.CrawlerTiktok.Video.TiktokUserVideo
{
    public class TikTokUserVideoItem
    {
        public string Id { get; set; }
        public long CreateTime { get; set; }
        public string Desc { get; set; }
        public TiktokUserVideoAuthor Author { get; set; }
        public TiktokUserVideoStas Stats { get; set; }
    }
}
