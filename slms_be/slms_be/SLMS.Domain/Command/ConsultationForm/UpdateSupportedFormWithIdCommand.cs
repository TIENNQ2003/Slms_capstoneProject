using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ConsultationForm
{
    public class UpdateSupportedFormWithIdCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
        public ConsultationStatus Status { get; set; }
    }
}
