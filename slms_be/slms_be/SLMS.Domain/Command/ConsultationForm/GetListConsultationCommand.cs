using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Consultations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ConsultationForm
{
    public class GetListConsultationCommand : IRequest<PaginationSet<ConsultationViewModel>>
    {
        public int PageIndex {  get; set; }

        public int PageSize {  get; set; }


    }
}
