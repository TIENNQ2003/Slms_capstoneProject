using SLMS.AI.Command.Gemini.GeminiGoogle;
using SLMS.AI.ViewModel;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Interface.Gemini.GeminiGoogle
{
    public interface IGeminiNewsService
    {
        Task<ResponseViewModel> ExtractContentAsync(ExtractContentCommand request);
        Task<ResponseViewModel> AnalyzeSentimentAsync(AnalyzeSentimentCommand request);
    }
}
