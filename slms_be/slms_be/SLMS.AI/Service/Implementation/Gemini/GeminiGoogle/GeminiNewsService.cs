using MediatR;
using SLMS.AI.Command.Gemini.GeminiGoogle;
using SLMS.AI.Service.Interface.Gemini.GeminiGoogle;
using SLMS.AI.ViewModel;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Implementation.Gemini.GeminiGoogle
{
    public class GeminiNewsService : IGeminiNewsService
    {
        private readonly IMediator _mediator;

        public GeminiNewsService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> ExtractContentAsync(ExtractContentCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> AnalyzeSentimentAsync(AnalyzeSentimentCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
