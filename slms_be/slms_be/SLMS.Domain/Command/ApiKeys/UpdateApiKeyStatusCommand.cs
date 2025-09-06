using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ApiKeys
{
    public class UpdateApiKeyStatusCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }    
        public ApikeyStatus? Status { get; set; }
    }
}
