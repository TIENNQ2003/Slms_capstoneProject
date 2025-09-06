using Microsoft.AspNetCore.Http;
using SLMS.Domain.Service.Interface.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.User
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContext;

        public CurrentUserService(IHttpContextAccessor httpContext)
        {
            _httpContext = httpContext;
        }

        private ClaimsIdentity GetClaimsIdentity()
        {
            return _httpContext.HttpContext?.User.Identity as ClaimsIdentity;
        }

        public string GetUserId()
        {
            return GetClaimsIdentity()?.Claims.FirstOrDefault(x => x.Type == "userId")?.Value;
        }

        public string GetRoleName()
        {
            return GetClaimsIdentity()?.Claims.FirstOrDefault(x => x.Type == "RoleName")?.Value;
        }
    }
}
