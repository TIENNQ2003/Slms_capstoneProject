using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Posts
{
    public class PostBaseHandler : BaseHandler
    {
        protected PostBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        protected async Task<bool> CheckPostExistByID(Guid Id)
        {
            return await _unitOfWork.Post.CheckExist(x => x.Id == Id);
        }
    }
}
