using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Tests.Helper.FaceBook
{
    public static class FacebookHelper
    {
        public static Func<IUnitOfWork, FacebookAccessTokens, Task<FacebookAccessTokens>> GetNewActiveAccessTokenAsync =
            (u, t) => Task.FromResult<FacebookAccessTokens>(null);

        public static Func<IUnitOfWork, Task<FacebookAccessTokens>> GetCurentActiveAccessTokenAsync =
            (u) => Task.FromResult<FacebookAccessTokens>(null);
    }
}
