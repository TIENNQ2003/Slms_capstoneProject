using MediatR;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiTiktok;
using SLMS.AI.Service.Interface.Gemini;
using SLMS.AI.Service.Interface.Gemini.GeminiTiktok;
using SLMS.AI.ViewModel;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Implementation.Gemini.GeminiTiktok
{
    public class GeminiPostSentimentTiktokService : IGeminiPostSentimentTiktokService
    {
        private readonly IMediator _mediator;

        public GeminiPostSentimentTiktokService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> GetSentimentPostAsync(GetSentimentPostTiktokCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
