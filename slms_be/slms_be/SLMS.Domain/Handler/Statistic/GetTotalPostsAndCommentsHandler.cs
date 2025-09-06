using MediatR;
using Microsoft.EntityFrameworkCore;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.ViewModel.Statistics;
using SLMS.Domain.ViewModel;
using System.Threading;
using System.Threading.Tasks;
using SLMS.Domain.Handler;
using Microsoft.AspNetCore.Http;
using System;
using Microsoft.Extensions.Logging;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetTotalPostsAndCommentsHandler : BaseHandler, IRequestHandler<GetTotalPostsAndCommentsQuery, ResponseViewModel>
    {
        private readonly ILogger<GetTotalPostsAndCommentsHandler> _logger;
        public GetTotalPostsAndCommentsHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetTotalPostsAndCommentsHandler> logger) : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle(GetTotalPostsAndCommentsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var totalPosts = await _unitOfWork.Post.GetQueryable().CountAsync(cancellationToken);
                var totalComments = await _unitOfWork.Comment.GetQueryable().CountAsync(cancellationToken);
                var result = new TotalPostsAndCommentsViewModel
                {
                    TotalPosts = totalPosts,
                    TotalComments = totalComments
                };
                return Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Statistic] Exception");
                return Error();
            }
        }
    }
} 