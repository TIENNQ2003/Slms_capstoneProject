using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Objects
{
    public class GetObjectByIdCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
    }
}
