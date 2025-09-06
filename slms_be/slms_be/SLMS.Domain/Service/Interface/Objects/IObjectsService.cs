using SLMS.Domain.Command.Objects;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.Objects
{
    public interface IObjectsService
    {
        Task<ResponseViewModel> CreateObject(CreateObjectCommand request);
        Task<ResponseViewModel> ImportExcelObject(ImportExcelObjectCommand request);
        Task<ResponseViewModel> GetObjectById(GetObjectByIdCommand request);
        Task<ResponseViewModel> UpdateObject(UpdateObjectCommand request);
        Task<ResponseViewModel> DeleteObject(DeleteObjectCommand request);
        Task<PaginationSet<ObjectViewModel>> ListingObjects(GetObjectsPaginationCommand request);
    }
}
