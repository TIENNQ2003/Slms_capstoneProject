using MediatR;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Service.Interface.Objects;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Objects
{
    public class ObjectsService :IObjectsService
    {
        private readonly IMediator _mediator;

        public ObjectsService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> CreateObject(CreateObjectCommand request)
        {
            return await _mediator.Send(request);
        }  
        public async Task<ResponseViewModel> ImportExcelObject(ImportExcelObjectCommand request)
        {
            return await _mediator.Send(request);
        }
        public async Task<ResponseViewModel> UpdateObject(UpdateObjectCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> DeleteObject(DeleteObjectCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<ObjectViewModel>> ListingObjects(GetObjectsPaginationCommand request)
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

        public async Task<ResponseViewModel> GetObjectById(GetObjectByIdCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
