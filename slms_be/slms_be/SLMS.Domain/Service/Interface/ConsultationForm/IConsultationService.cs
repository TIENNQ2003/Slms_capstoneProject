using SLMS.Domain.Command.ConsultationForm;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Consultations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.ConsultationForm
{
    public interface IConsultationService
    {
        Task<ResponseViewModel> CreateConsultation(CreateConsultationCommand request);

        Task<ResponseViewModel> CreateSupportForm(CreateSupportFormCommand request);

        Task<ResponseViewModel> GetConsultationById(GetConsultationByIdCommand request);

        Task<ResponseViewModel> UpdateConsultation(UpdateConsultationCommand request);

        Task<ResponseViewModel> UpdateSupportedForm(UpdateSupportedFormWithIdCommand request);

        Task<ResponseViewModel> DeleteConsultation(DeleteConsultationCommand request);

        Task<ResponseViewModel> DeleteSupportedForm(DeleteSupportedFormCommand request);

        Task<PaginationSet<ConsultationViewModel>> GetListConsultations(GetListConsultationCommand request);

        Task<PaginationSet<SupportedFormViewModel>> GetListSupportedForm(GetListSupportedFormCommand request);
    }
}
