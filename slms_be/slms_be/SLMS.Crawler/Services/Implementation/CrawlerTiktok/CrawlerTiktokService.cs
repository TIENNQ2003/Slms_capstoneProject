using MediatR;
using SLMS.Crawler.Service.Interface.CrawlerTiktok;
using SLMS.Crawler.ViewModel.Posts;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Crawl.ViewModel.CrawlerTiktok.Comment;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawler.Command.CrawlerTiktok;
using SLMS.Crawl.ViewModel;

namespace SLMS.Crawler.Service.Implementation.CrawlerTiktok
{
    public class CrawlerTiktokService : ICrawlerTiktokService
    {
        private readonly IMediator _mediator;

        public CrawlerTiktokService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> GetCommentsOfTiktokAsync(GetCommentTiktokCommand request)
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


        public async Task<ResponseViewModel> GetUserVideosTiktokAsync(GetUserVideosCommand request)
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

        public async Task<ResponseViewModel> SearchVideosTiktokByKeywordAsync(GetVieoBykeywordCommand request)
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
