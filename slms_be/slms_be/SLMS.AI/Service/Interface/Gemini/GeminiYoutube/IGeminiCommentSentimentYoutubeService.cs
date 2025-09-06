using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiYoutube;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Service.Interface.Gemini.GeminiYoutube
{
    public interface IGeminiCommentSentimentYoutubeService
    {
        Task<ResponseViewModel> GetSentimentCommentAsync(GetSentimentCommentYoutubeCommand request);
    }
}
