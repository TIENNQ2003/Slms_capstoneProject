using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Settings
{
    public class SettingBaseHandler :BaseHandler
    {
        protected SettingBaseHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        protected SettingBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        protected async Task<bool> CheckSettingExist(Guid id)
        {
            return await _unitOfWork.Setting.CheckExist(x => x.Id == id && x.IsActive == true);
        }
        protected async Task<bool>CheckSettingTypeExsit(string Type)
        {
            return await _unitOfWork.Setting.CheckExist(x=>x.Type.ToLower().Equals(Type.ToLower()) && x.IsActive == true);
        }
    }
}
