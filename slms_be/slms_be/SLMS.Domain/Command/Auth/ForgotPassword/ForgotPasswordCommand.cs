using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Auth.ForgotPassword
{
    public class ForgotPasswordCommand :  IRequest<ResponseViewModel>
    {
        public string Email { get; set; }

    }
}
