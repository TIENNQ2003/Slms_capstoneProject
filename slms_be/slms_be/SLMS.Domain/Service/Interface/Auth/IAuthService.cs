using SLMS.Domain.Command.Auth.ForgotPassword;
using SLMS.Domain.Command.Auth.SignIn;
using SLMS.Domain.Command.Auth.SignUp;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users.Profile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.Auth
{
    public interface IAuthService
    {
        Task<ResponseViewModel> SignIn(SignInCommand request);

        Task<ResponseViewModel> RequestOtp(RequestOtpCommand request);

        Task<ResponseViewModel> VerifyOtp(VerifyOtpCommand request);

        Task<ResponseViewModel> ForgotPassword(ForgotPasswordCommand request);

        Task<ResponseViewModel> ChangePassword(ChangePasswordCommand request);

        Task<ResponseViewModel> SignInWithGoogle(SignInWithGoogleCommand request);

        Task<ResponseViewModel> GetProfile(GetProfileQuery userProfileViewModel);
    }
}
