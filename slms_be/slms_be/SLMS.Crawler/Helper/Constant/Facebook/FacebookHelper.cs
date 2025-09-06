using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace SLMS.Crawler.Helper.Facebook
{
    public class FacebookHelper
    {

        public static async Task<FacebookAccessTokens?> GetCurentActiveAccessTokenAsync(IUnitOfWork _unitOfWork)
        {
            return await _unitOfWork.FacebookAccessToken
              .FindAll(x => x.IsActive == true)
              .FirstOrDefaultAsync();
        }

        public static async Task<FacebookAccessTokens?> GetNewActiveAccessTokenAsync(IUnitOfWork _unitOfWork , FacebookAccessTokens expiredToken)
        {
            if (expiredToken == null) return null;

            expiredToken.IsActive = false;
            expiredToken.IsExpired = true;
            expiredToken.ExpiredDate = DateTime.UtcNow;
            _unitOfWork.FacebookAccessToken.Update(expiredToken);

            var newToken = await _unitOfWork.FacebookAccessToken
            .FindAll(x => x.IsExpired == false && x.IsActive == false)
            .FirstOrDefaultAsync();

            if (newToken == null)
            {
                return null;
            }

            newToken.IsActive = true;
            newToken.StartedUseDate = DateTime.UtcNow;
            _unitOfWork.FacebookAccessToken.Update(newToken);

            await _unitOfWork.CommitAsync();

            return newToken;
        }

    }
}
