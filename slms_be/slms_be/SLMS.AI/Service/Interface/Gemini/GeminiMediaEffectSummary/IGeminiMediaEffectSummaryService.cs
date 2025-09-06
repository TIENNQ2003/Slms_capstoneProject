using SLMS.AI.ViewModel;
using SLMS.AI.ViewModel.GeminiPrompt;

namespace SLMS.AI.Service.Interface.Gemini.GeminiMediaEffectSummary
{
    public interface IGeminiMediaEffectSummaryService
    {
        Task<ResponseViewModel> AnalyzeMediaEffectSummary(MediaEffectPromptCommand request);
    }
}
