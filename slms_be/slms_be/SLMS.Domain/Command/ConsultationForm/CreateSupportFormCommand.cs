using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ConsultationForm
{
    public class CreateSupportFormCommand : IRequest<ResponseViewModel>
    {

        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        public string? DetailDemand { get; set; }

       


    }
}
