using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Crawl.ViewModel;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Comment;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Video;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawler.Command.CrawlerYoutube;

namespace SLMS.Crawler.Service.Interface.CrawlerYoutube
{
    public interface ICrawlerYoutubeService
    {
        public Task<ResponseViewModel> SearchVideosYoutubeByKeywordAsync(GetVideoByKeywordCommand request);
        public Task<ResponseViewModel> GetCommentsOfYoutubeVideosAsync(GetCommentYoutubeCommand request);
        public Task<ResponseViewModel> GetChannelVideosYoutubeAsync(GetChannelCommand request);
    }
}
