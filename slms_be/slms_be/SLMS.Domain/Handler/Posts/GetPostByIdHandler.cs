using MediatR;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Posts;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Posts
{
    public class GetPostByIdHandler : PostBaseHandler, IRequestHandler<GetPostByIdCommand, ResponseViewModel>
    {
        public GetPostByIdHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        public async Task<ResponseViewModel> Handle(GetPostByIdCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "401",
                        Message = "Người dùng chưa đăng nhập.",
                    };
                }
                var checkPost = _unitOfWork.Post.GetQueryable().FirstOrDefault(x => x.Id == request.Id);
                if (checkPost == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Bài viết không tồn tại.",
                        Data = request
                    };
                }
                var result = new PostViewModel
                {
                    Id = checkPost.Id,
                    Content = checkPost.Content,
                    CommentCount = checkPost.CommentCount,
                    CreatedBy = checkPost.CreatedBy,
                    AuthorImageUrl = checkPost.AuthorImageUrl,
                    IsActive = checkPost.IsActive,
                    MediaEffectSummary = checkPost.MediaEffectSummary,
                    MediaEffectType = checkPost.MediaEffectType,
                    ObjectId = checkPost.ObjectId,
                    OriginPostId = checkPost.OriginPostId,
                    OriginUrl = checkPost.OriginUrl,
                    PostPlatform = checkPost.PostPlatform,
                    PublishDate = checkPost.PublishDate,
                    ReactionCount = checkPost.ReactionCount,
                    ReactionDetail = checkPost.ReactionDetail,
                    ReshareCount = checkPost.ReshareCount,
                    SentimentType = checkPost.SentimentType,
                    SummaryContent = checkPost.SummaryContent,
                    Title = checkPost.Title,
                    TopicId = checkPost.TopicId,
                    ViewCount = checkPost.ViewCount,
                };
                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi đã xảy ra khi tìm bài viết.",
                    Data=ex.Message
                };
            }
        }
    }
}
