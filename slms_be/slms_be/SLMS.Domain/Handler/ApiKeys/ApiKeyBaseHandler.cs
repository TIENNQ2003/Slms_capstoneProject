using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.PayOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeys
{
    public class ApiKeyBaseHandler : BaseHandler
    {
        protected ApiKeyApiSettings _apiKeyApiSettings;
        public ApiKeyBaseHandler(IUnitOfWork unitOfWork,
             IHttpContextAccessor httpContext,
             IOptions<ApiKeyApiSettings> apiKeyApiSettings) : base(unitOfWork, httpContext)
        {
            _apiKeyApiSettings = apiKeyApiSettings.Value;
        }
        protected string Key => _apiKeyApiSettings.Key;
        protected string IV => _apiKeyApiSettings.IV;
    }
}
