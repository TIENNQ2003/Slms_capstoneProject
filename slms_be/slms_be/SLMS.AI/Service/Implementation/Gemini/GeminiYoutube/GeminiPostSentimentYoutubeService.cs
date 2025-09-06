using MediatR;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiYoutube;
using SLMS.AI.Service.Interface.Gemini;
using SLMS.AI.Service.Interface.Gemini.GeminiYoutube;
using SLMS.AI.ViewModel;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Implementation.Gemini.GeminiYoutube
{
    public class GeminiPostSentimentYoutubeService : IGeminiPostSentimentYoutubeService
    {
        private readonly IMediator _mediator;

        public GeminiPostSentimentYoutubeService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> GetSentimentPostAsync(GetSentimentPostYoutubeCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
