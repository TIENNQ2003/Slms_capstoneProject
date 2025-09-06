using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Auth.SignIn
{
    public class SignInCommand : IRequest<ResponseViewModel>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
