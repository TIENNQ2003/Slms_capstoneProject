using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.Handler.Objects;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Posts
{
    public class UpdatePostHandler : PostBaseHandler, IRequestHandler<UpdatePostCommand, ResponseViewModel>
    {

        public UpdatePostHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
            : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return new ResponseViewModel
                    {
                        StatusCode="401",
                        Message="Người dùng chưa đăng nhập.",
                    };
                }
                var postToUpdate = await _unitOfWork.Post.GetQueryable().FirstOrDefaultAsync(x => x.Id == request.Id);
                if (postToUpdate == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Bài viết không tồn tại.",
                        Data = request
                    };
                }

                postToUpdate.ReactionCount = request.ReactionCount ?? postToUpdate.ReactionCount;
                postToUpdate.ReactionDetail = request.ReactionDetail ?? postToUpdate.ReactionDetail;
                postToUpdate.SentimentType = request.SentimentType ?? postToUpdate.SentimentType;
                postToUpdate.MediaEffectType = request.MediaEffectType ?? postToUpdate.MediaEffectType;
                postToUpdate.ReshareCount = request.ReshareCount ?? postToUpdate.ReshareCount;
                postToUpdate.CommentCount = request.CommentCount ?? postToUpdate.CommentCount;
                postToUpdate.ViewCount = request.ViewCount ?? postToUpdate.ViewCount;
                postToUpdate.MediaEffectSummary = request.MediaEffectSummary ?? postToUpdate.MediaEffectSummary;

                _unitOfWork.Post.Update(postToUpdate);

                var result = await _unitOfWork.CommitAsync();

                return new ResponseViewModel
                {
                    StatusCode = "201",
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi đã xảy ra khi cập nhật bài viết.",
                    Data = ex.Message
                };
            }
        }
    }
}
