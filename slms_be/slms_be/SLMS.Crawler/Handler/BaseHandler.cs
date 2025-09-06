using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Crawler.Handler
{
    public class BaseHandler
    {
        protected readonly IHttpContextAccessor _httpContext;
        protected readonly HttpClient _httpClient;
        protected readonly IUnitOfWork _unitOfWork;

        public BaseHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public BaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
        {
            _unitOfWork = unitOfWork;
            _httpContext = httpContext;
        }

        public string GetCurrentUserId()
        {
            var identity = _httpContext.HttpContext.User.Identity as ClaimsIdentity;
            var userClaim = identity?.Claims.SingleOrDefault(x => x.Type.Equals("userId"));
            return userClaim?.Value;
        }

        //public decimal? GetCurrentUserBalance()
        //{
        //    var identity = _httpContext.HttpContext.User.Identity as ClaimsIdentity;
        //    var userClaim = identity?.Claims.SingleOrDefault(x => x.Type.Equals("userId"));
        //    var wallet = _unitOfWork.Wallet.GetQueryable().FirstOrDefault(x => x.UserId == Guid.Parse(userClaim.Value));
        //    return wallet.Balance;
        //}
        public string GetCurrentRoleName()
        {
            var identity = _httpContext.HttpContext.User.Identity as ClaimsIdentity;
            var userClaim = identity?.Claims.SingleOrDefault(x => x.Type.Equals("RoleName"));
            return userClaim?.Value;
        }
        public string GetCurrentUser()
        {
            var identity = _httpContext.HttpContext.User.Identity as ClaimsIdentity;
            var userClaim = identity?.Claims.SingleOrDefault(x => x.Type.Equals("userId"));
            return userClaim?.Value;
        }

    }
}
