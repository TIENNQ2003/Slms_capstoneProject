using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Report
{
    public class EmailSettingBaseHandler : BaseHandler
    {
        protected EmailSettingBaseHandler(IUnitOfWork unitOfWork,  IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
            // Initialize any common dependencies or services here
        }


    }
}
