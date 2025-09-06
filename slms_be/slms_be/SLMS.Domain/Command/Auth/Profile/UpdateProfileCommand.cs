using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Auth.Profile
{
    public class UpdateProfileCommand : IRequest<ResponseViewModel>
    {
        public string FullName { get; set; }
        public string Address { get; set; }


    }
}
