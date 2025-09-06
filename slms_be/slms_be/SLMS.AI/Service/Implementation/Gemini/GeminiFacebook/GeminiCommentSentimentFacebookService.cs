using MediatR;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiFacebook;
using SLMS.AI.Command.Gemini.GeminiFacebook;
using SLMS.AI.Service.Interface.Gemini;
using SLMS.AI.Service.Interface.Gemini.GeminiFacebook;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Service.Implementation.Gemini.GeminiFacebook
{
    public class GeminiCommentSentimentFacebookService : IGeminiCommentSentimentFacebookService
    {
        private readonly IMediator _mediator;

        public GeminiCommentSentimentFacebookService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> GetSentimentCommentAsync(GetSentimentCommentFacebookCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
