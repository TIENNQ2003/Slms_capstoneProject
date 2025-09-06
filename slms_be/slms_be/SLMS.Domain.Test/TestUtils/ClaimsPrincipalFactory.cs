using System;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace SLMS.Domain.Test.TestUtils
{
    public static class ClaimsPrincipalFactory
    {
        public static IHttpContextAccessor CreateHttpContextAccessor(Guid userId)
        {
            var claims = new List<Claim>
            {
                new Claim("userId", userId.ToString())
            };
            var identity = new ClaimsIdentity(claims, authenticationType: "TestAuth");
            var principal = new ClaimsPrincipal(identity);

            var httpContext = new DefaultHttpContext
            {
                User = principal
            };

            return new HttpContextAccessor
            {
                HttpContext = httpContext
            };
        }
    }
}


