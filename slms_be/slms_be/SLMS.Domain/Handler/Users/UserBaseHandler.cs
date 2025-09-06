using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Users
{
    public class UserBaseHandler : BaseHandler
    {
        protected UserBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        protected async Task<bool> CheckUserExist(string Email, string Phone)
        {
            return await _unitOfWork.User.CheckExist(x => (x.Email.Equals(Email)|| x.Phone.Equals(Phone)) && x.IsActive==true);
        }
        protected async Task<bool> CheckUserExistByID(Guid Id)
        {
            return await _unitOfWork.User.CheckExist(x => x.Id == Id && x.IsActive==true);
        }
        protected string GenerateRandomPassword(int length = 8)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789@`~!@#$%^&*_+";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
