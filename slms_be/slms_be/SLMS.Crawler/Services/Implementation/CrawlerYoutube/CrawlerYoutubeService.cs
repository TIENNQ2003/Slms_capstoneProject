using MediatR;
using SLMS.Crawl.ViewModel;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Comment;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Video;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawler.Command.CrawlerYoutube;
using SLMS.Crawler.Service.Interface.CrawlerYoutube;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Service.Implementation.CrawlerYoutube
{
    public class CrawlerYoutubeService : ICrawlerYoutubeService
    {
        private readonly IMediator _mediator;
        public CrawlerYoutubeService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> GetChannelVideosYoutubeAsync(GetChannelCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }

        public async Task<ResponseViewModel> GetCommentsOfYoutubeVideosAsync(GetCommentYoutubeCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }

        public async Task<ResponseViewModel> SearchVideosYoutubeByKeywordAsync(GetVideoByKeywordCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }
    }
}
