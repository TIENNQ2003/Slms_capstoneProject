using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiFacebook;
using SLMS.AI.ViewModel;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Interface.Gemini.GeminiFacebook
{
    public interface IGeminiPostSentimentFacebookService
    {
        Task<ResponseViewModel> GetSentimentPostAsync(GetSentimentPostFacebookCommand request);
    }
}
