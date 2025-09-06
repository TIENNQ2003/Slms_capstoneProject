using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Users
{
    public class GetUserByUserIdCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
    }
}
