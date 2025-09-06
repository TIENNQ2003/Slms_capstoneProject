using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeyUsages
{
    public class ApiKeyUsageBaseHandler : BaseHandler
    {
        public ApiKeyUsageBaseHandler(IUnitOfWork unitOfWork,
             IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
    }
}
