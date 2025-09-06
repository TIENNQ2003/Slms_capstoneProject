namespace SLMS.Crawler.ViewModel.CrawlerTiktok.Video.TiktokUserVideo
{
    public class TikTokSearchUserVideoData
    {
        public string Cursor { get; set; }
        public bool HasMore { get; set; }
        public List<TikTokUserVideoItem> ItemList { get; set; }
    }
}
