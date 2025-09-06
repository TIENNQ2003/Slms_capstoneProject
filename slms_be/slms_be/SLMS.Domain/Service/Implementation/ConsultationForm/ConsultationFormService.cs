using MediatR;
using SLMS.Domain.Command.ConsultationForm;
using SLMS.Domain.Service.Interface.ConsultationForm;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Consultations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.ConsultationForm
{
    public class ConsultationFormService : IConsultationService
    {
        private readonly IMediator _mediator;

        public ConsultationFormService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> CreateConsultation(CreateConsultationCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> CreateSupportForm(CreateSupportFormCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> UpdateConsultation(UpdateConsultationCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> UpdateSupportedForm(UpdateSupportedFormWithIdCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> DeleteConsultation(DeleteConsultationCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> DeleteSupportedForm(DeleteSupportedFormCommand request)
        {
            return await _mediator.Send(request);
        }
        public async Task<ResponseViewModel> GetConsultationById(GetConsultationByIdCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<ConsultationViewModel>> GetListConsultations(GetListConsultationCommand request)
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

        public async Task<PaginationSet<SupportedFormViewModel>> GetListSupportedForm(GetListSupportedFormCommand request)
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
    }
}
