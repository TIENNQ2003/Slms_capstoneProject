using MediatR;
using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiYoutube;
using SLMS.AI.Service.Interface.Gemini;
using SLMS.AI.Service.Interface.Gemini.GeminiYoutube;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Service.Implementation.Gemini.GeminiYoutube
{
    public class GeminiCommentSentimentYoutubeService : IGeminiCommentSentimentYoutubeService
    {
        private readonly IMediator _mediator;

        public GeminiCommentSentimentYoutubeService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> GetSentimentCommentAsync(GetSentimentCommentYoutubeCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
