using MediatR;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Auth.SignUp
{
    public class VerifyOtpCommand : IRequest<ResponseViewModel>
    {
        public string Email { get; set; }
        public string OTP { get; set; }


    }
}
