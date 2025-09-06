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
using SLMS.Domain.ViewModel;
using System.Net;

namespace SLMS.Domain.Handler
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

        public string GetCurrentUserId() {
            // Kiểm tra HttpContext có null không
            if (_httpContext?.HttpContext?.User?.Identity == null)
                return null;

            var identity = _httpContext.HttpContext.User.Identity as ClaimsIdentity;
            var userClaim = identity?.Claims.SingleOrDefault(x => x.Type.Equals("userId"));
            return userClaim?.Value;
        }
        public string GetCurrentRoleName() {
            var identity = _httpContext.HttpContext.User.Identity as ClaimsIdentity;
            var userClaim = identity?.Claims.SingleOrDefault(x => x.Type.Equals("RoleName"));
            return userClaim?.Value;
        }
        public string GetCurrentUser() {
            var identity = _httpContext.HttpContext.User.Identity as ClaimsIdentity;
            var userClaim = identity?.Claims.SingleOrDefault(x => x.Type.Equals("userId"));
            return userClaim?.Value;
        }

        protected ResponseViewModel Success(object data = null, string message = "Success")
            => new ResponseViewModel { Data = data, StatusCode = ((int)HttpStatusCode.OK).ToString(), Message = message };

        protected ResponseViewModel BadRequest(string message = "Bad request")
            => new ResponseViewModel { StatusCode = ((int)HttpStatusCode.BadRequest).ToString(), Message = message };

        protected ResponseViewModel NotFound(string message = "Not found")
            => new ResponseViewModel { StatusCode = ((int)HttpStatusCode.NotFound).ToString(), Message = message };

        protected ResponseViewModel Created(object data = null, string message = "Created")
            => new ResponseViewModel { Data = data, StatusCode = ((int)HttpStatusCode.Created).ToString(), Message = message };

        protected ResponseViewModel Error(string message = "Internal server error")
            => new ResponseViewModel { StatusCode = ((int)HttpStatusCode.InternalServerError).ToString(), Message = message };
    }
}
