using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.ApiKeys
{
    public class DeleteApiKeysCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
    }
}
