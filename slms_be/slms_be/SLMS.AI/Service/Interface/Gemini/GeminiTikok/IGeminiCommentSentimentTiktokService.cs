using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiTiktok;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Service.Interface.Gemini.GeminiTiktok
{
    public interface IGeminiCommentSentimentTiktokService
    {
        Task<ResponseViewModel> GetSentimentCommentAsync(GetSentimentCommentTiktokCommand request);
    }
}
