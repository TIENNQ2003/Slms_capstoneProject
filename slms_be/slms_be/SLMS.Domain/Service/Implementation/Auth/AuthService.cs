using MediatR;
using SLMS.Domain.Command.Auth.ForgotPassword;
using SLMS.Domain.Command.Auth.SignIn;
using SLMS.Domain.Command.Auth.SignUp;
using SLMS.Domain.Service.Interface.Auth;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IMediator _mediator;

        public AuthService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ResponseViewModel> RequestOtp(RequestOtpCommand request)
        {
            return await _mediator.Send(request);
        }

        public Task<ResponseViewModel> SignIn(SignInCommand request)
        {
            return _mediator.Send(request);
        }

        public Task<ResponseViewModel> SignInWithGoogle(SignInWithGoogleCommand request)
        {
            return _mediator.Send(request);
        }

        public async Task<ResponseViewModel> VerifyOtp(VerifyOtpCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> ForgotPassword(ForgotPasswordCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> ChangePassword(ChangePasswordCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> GetProfile(GetProfileQuery request)
        {
            return await _mediator.Send(request);
        }






    }
}
