using MediatR;
using SLMS.Domain.Command.AdminStatistics.AdminSettings;
using SLMS.Domain.Service.Interface.AdminStatistics.AdminSettings;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.AdminStatistics.AdminSettings
{
    public class AdminSettingService : IAdminSettingService
    {
        private readonly IMediator _mediator;

        public AdminSettingService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public Task<ResponseViewModel> Listing()
        {
            throw new NotImplementedException();
        }

        public async Task<ResponseViewModel> ListingSystemSetting(ListSystemSettingCommand request)
        {
            return await _mediator.Send(request);
        }


        public async Task<ResponseViewModel> UpdateSystemSetting(UpdateSystemSettingCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
