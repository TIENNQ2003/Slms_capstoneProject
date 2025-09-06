using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ConsultationForm
{
    public class CreateConsultationCommand :  IRequest<ResponseViewModel>
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public string Company { get; set; }
        public string Position {  get; set; }
        public string? DetailDemand { get; set; }
    }
}
