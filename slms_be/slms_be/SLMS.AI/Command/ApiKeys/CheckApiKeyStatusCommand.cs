using MediatR;
using SLMS.AI.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.AI.Command.ApiKeys
{
    public class CheckApiKeyStatusCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
    }
}
