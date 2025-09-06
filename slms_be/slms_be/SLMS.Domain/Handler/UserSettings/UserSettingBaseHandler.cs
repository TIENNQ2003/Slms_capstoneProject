using Training.Data.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace SLMS.Domain.Handler.UserSettings
{
    public class UserSettingBaseHandler : BaseHandler
    {
        protected UserSettingBaseHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        
        protected UserSettingBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : 
            base(unitOfWork, httpContext)
        {
        }

        protected async Task<Entity.EntityModel.UserSettings> getSettingByUserIdAndType(string type, string userId)
        {
            try
            {
                if (!Guid.TryParse(userId, out var userIdGuid))
                {
                    return null;
                }
                var setting = await _unitOfWork.UserSetting
                    .FindAll(x => x.SystemUserSettings.Type == type && 
                                  x.CreatedBy == userIdGuid, 
                        x => x.SystemUserSettings)
                    .FirstOrDefaultAsync();
                return setting;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }    
}
