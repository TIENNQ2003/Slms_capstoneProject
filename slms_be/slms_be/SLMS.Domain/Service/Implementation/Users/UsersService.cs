using MediatR;
using SLMS.Domain.Command.Users;
using SLMS.Domain.Service.Interface.Users;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Users
{
    public class UsersService : IUsersService
    {
        private readonly IMediator _mediator;

        public UsersService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> CreateUser(CreateUserCommand request)
        {
            return await _mediator.Send(request);
        }
        public async Task<ResponseViewModel> UpdateUser(UpdateUserCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> DeleteUser(DeleteUserCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<UserViewModel>> ListingUsers(GetUsersPaginationCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }

        public async Task<ResponseViewModel> GetUserById(GetUserByUserIdCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<ResponseViewModel> ResetPassword(ResetPasswordCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
