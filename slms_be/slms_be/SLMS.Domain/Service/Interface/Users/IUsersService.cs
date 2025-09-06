using SLMS.Domain.Command.Users;
using SLMS.Domain.Command.Users;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.Users
{
    public interface IUsersService
    {
        Task<ResponseViewModel> CreateUser(CreateUserCommand request);
        Task<ResponseViewModel> ResetPassword(ResetPasswordCommand request);
        Task<ResponseViewModel> GetUserById(GetUserByUserIdCommand request);
        Task<ResponseViewModel> UpdateUser(UpdateUserCommand request);
        Task<ResponseViewModel> DeleteUser(DeleteUserCommand request);
        Task<PaginationSet<UserViewModel>> ListingUsers(GetUsersPaginationCommand request);
    }
}
