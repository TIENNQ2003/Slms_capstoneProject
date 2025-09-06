using DocumentFormat.OpenXml.Wordprocessing;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.Users;
using SLMS.Domain.Extensions;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Users
{
    public class ListingUserHandler : UserBaseHandler, IRequestHandler<GetUsersPaginationCommand, PaginationSet<UserViewModel>>
    {
        public ListingUserHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        public virtual async Task<PaginationSet<UserViewModel>> Handle(GetUsersPaginationCommand request, CancellationToken cancellationToken)
        {
            if (request.PageIndex == 0)
            {
                request.PageIndex = 1;
            }
            if (request.PageSize == 0)
            {
                request.PageSize = 10;
            }
            var Users = _unitOfWork.User.GetQueryable();
            if (!string.IsNullOrWhiteSpace(request.SearchName))
            {
                Users = Users.Where(x => x.Email.Contains(request.SearchName) || x.FullName.Contains(request.SearchName) || x.Phone.Contains(request.SearchName)
                || x.Address.Contains(request.SearchName));
            }
            var query = from user in Users where user.IsActive==true
                        //join wallet in _unitOfWork.Wallet.GetQueryable()
                        //    on user.Id equals wallet.UserId into userWallets
                        //from uw in userWallets.DefaultIfEmpty() // LEFT JOIN
                        select new UserViewModel
                        {
                            Id = user.Id,
                            Email = user.Email,
                            Phone = user.Phone,
                            FullName = user.FullName,
                            Address = user.Address,
                            CreatedDate = user.CreatedDate,
                            MaxCrawlTime=user.MaxCrawlTime,
                            //Balance = uw != null ? uw.Balance : 0,
                            IsActive=user.IsActive,

                        };

            query = query.OrderByDescending(x => x.CreatedDate);

            var result = await query.Pagination(request.PageIndex, request.PageSize);
            //var result = await query.Pagination(request.PageIndex, request.PageSize, request.Sort);
            return result;
        }
    }
}
