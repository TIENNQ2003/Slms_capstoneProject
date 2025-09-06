using MediatR;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiFacebook;
using SLMS.AI.Service.Interface.Gemini;
using SLMS.AI.Service.Interface.Gemini.GeminiFacebook;
using SLMS.AI.ViewModel;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Implementation.Gemini.GeminiFacebook
{
    public class GeminiPostSentimentFacebookService : IGeminiPostSentimentFacebookService
    {
        private readonly IMediator _mediator;

        public GeminiPostSentimentFacebookService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> GetSentimentPostAsync(GetSentimentPostFacebookCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
