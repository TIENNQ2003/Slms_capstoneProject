using SLMS.Domain.ViewModel.StorageNotification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.DataStorage
{
    public interface IEmailTemplateService
    {


        Task<string> RenderStorageNotificationAsync(
        StorageNotificationViewModel model
   );
    }
}
