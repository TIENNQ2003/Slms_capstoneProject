using MediatR;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiFacebook;
using SLMS.AI.Command.Gemini.GeminiTiktok;
using SLMS.AI.Service.Interface.Gemini;
using SLMS.AI.Service.Interface.Gemini.GeminiTiktok;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Service.Implementation.Gemini.GeminiTiktok
{
    public class GeminiCommentSentimentTiktokService : IGeminiCommentSentimentTiktokService
    {
        private readonly IMediator _mediator;

        public GeminiCommentSentimentTiktokService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> GetSentimentCommentAsync(GetSentimentCommentTiktokCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
