using SLMS.AI.Command.Gemini;
using SLMS.AI.Command.Gemini.GeminiTiktok;
using SLMS.AI.ViewModel;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Service.Interface.Gemini.GeminiTiktok
{
    public interface IGeminiPostSentimentTiktokService
    {
        Task<ResponseViewModel> GetSentimentPostAsync(GetSentimentPostTiktokCommand request);
    }
}
