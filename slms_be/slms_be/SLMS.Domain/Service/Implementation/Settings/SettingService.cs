using MediatR;
using SLMS.Domain.Command.Settings;
using SLMS.Domain.Service.Interface.Settings;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Settings
{
    public class SettingService : ISettingService
    {
        private readonly IMediator _mediator;

        public SettingService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> CreateSetting(CreateSettingCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> DeleteSetting(DeleteSettingCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<Entity.EntityModel.Settings>> Listing(GetSettingsPaginationCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }

        public async Task<ResponseViewModel> UpdateSetting(UpdateSettingCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
