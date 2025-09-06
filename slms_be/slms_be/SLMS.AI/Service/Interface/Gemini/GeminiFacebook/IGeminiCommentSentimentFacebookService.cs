using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiFacebook;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Service.Interface.Gemini.GeminiFacebook
{
    public interface IGeminiCommentSentimentFacebookService
    {
        Task<ResponseViewModel> GetSentimentCommentAsync(GetSentimentCommentFacebookCommand request);
    }
}
