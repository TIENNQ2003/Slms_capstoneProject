using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Auth.SignIn
{
    public class SignInWithGoogleCommand : IRequest<ResponseViewModel>
    {
        public string AccessToken { get; set; }

    }
}
