using SLMS.Domain.Command.MediaEffectSummary;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.MediaEffectSummary
{
    public interface IMediaEffectSummaryService
    {
        Task<ResponseViewModel> GetMediaEffectSummary(GetMediaEffectSummaryByPostIdCommand request);
        Task<ResponseViewModel> GetMediaEffectSummaryByPostId(GetMediaEffectSummaryByPostIdCommand request);
    }
}
