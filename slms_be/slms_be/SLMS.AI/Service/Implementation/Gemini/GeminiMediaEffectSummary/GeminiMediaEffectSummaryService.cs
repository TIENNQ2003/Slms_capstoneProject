using MediatR;
using SLMS.AI.Service.Interface.Gemini.GeminiMediaEffectSummary;
using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.GeminiPrompt;

namespace SLMS.AI.Service.Implementation.Gemini.GeminiMediaEffectSummary
{
    public class GeminiMediaEffectSummaryService : IGeminiMediaEffectSummaryService
    {
        private readonly IMediator _mediator;

        public GeminiMediaEffectSummaryService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> AnalyzeMediaEffectSummary(MediaEffectPromptCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
