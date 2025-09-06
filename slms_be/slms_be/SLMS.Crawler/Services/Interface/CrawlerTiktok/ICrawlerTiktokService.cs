using SLMS.Crawler.ViewModel;
using SLMS.Crawler.ViewModel.Posts;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawl.ViewModel.CrawlerTiktok.Comment;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawl.ViewModel;

namespace SLMS.Crawler.Service.Interface.CrawlerTiktok
{
    public interface ICrawlerTiktokService
    {
        public Task<ResponseViewModel> SearchVideosTiktokByKeywordAsync(GetVieoBykeywordCommand request);
        public Task<ResponseViewModel> GetCommentsOfTiktokAsync(GetCommentTiktokCommand request);
        public Task<ResponseViewModel> GetUserVideosTiktokAsync(GetUserVideosCommand request);
    }
}
