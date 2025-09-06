using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.MediaEffectSummary
{
    public class MediaEffectSummaryBaseHandler : BaseHandler
    {
        protected MediaEffectSummaryBaseHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
