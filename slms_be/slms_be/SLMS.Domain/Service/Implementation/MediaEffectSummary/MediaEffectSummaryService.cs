using MediatR;
using SLMS.Domain.Command.MediaEffectSummary;
using SLMS.Domain.Service.Interface.MediaEffectSummary;
using SLMS.Domain.Service.Interface.Posts;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.MediaEffectSummary
{
    public class MediaEffectSummaryService : IMediaEffectSummaryService
    {
        private readonly IMediator _mediator;

        public MediaEffectSummaryService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> GetMediaEffectSummary(GetMediaEffectSummaryByPostIdCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetMediaEffectSummaryByPostId(GetMediaEffectSummaryByPostIdCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
