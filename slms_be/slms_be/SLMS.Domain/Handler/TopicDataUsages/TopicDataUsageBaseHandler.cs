using Microsoft.AspNetCore.Http;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.TopicDataUsages
{
    public class TopicDataUsageBaseHandler : BaseHandler
    {
        public TopicDataUsageBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
    }
}

