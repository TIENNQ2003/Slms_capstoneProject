using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Topic
{
    public class TopicBaseHandler : BaseHandler
    {
        protected TopicBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }

        protected async Task<bool> CheckTopicExist(string name)
        {
            return await _unitOfWork.Topic.CheckExist(x => x.Name == name);
        }
        protected async Task<bool> CheckTopicExistByID(Guid Id)
        {
            return await _unitOfWork.Topic.CheckExist(x => x.Id == Id);
        }
    }
} 