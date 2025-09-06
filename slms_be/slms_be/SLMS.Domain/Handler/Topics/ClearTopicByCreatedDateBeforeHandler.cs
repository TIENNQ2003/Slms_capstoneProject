using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.ViewModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Topic
{
    public class ClearTopicByCreatedDateBeforeHandler : TopicBaseHandler, IRequestHandler<ClearTopicByCreatedDateBefore, ResponseViewModel>
    {
        public ClearTopicByCreatedDateBeforeHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
            : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(ClearTopicByCreatedDateBefore request, CancellationToken cancellationToken)
        {
            if (request.Date == null)
            {
                return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Vui lòng truyền ngày hợp lệ.",
                    Data = null
                };
            }

            var date = request.Date.Value;

            var currentUserId = GetCurrentUserId();
            var topics = await _unitOfWork.Topic
                .GetQueryable(t => t.CreatedDate < date && t.CreatedBy.ToString() == currentUserId)
                .ToListAsync(cancellationToken);

            if (!topics.Any())
            {
                return new ResponseViewModel
                {
                    StatusCode = "404",
                    Message = "Không tìm thấy topic nào được tạo trước thời điểm chỉ định.",
                    Data = null
                };
            }

            var topicIds = topics.Select(t => t.Id).ToList();

            using var transaction = _unitOfWork.BeginTransactionScope();
            try
            {
                var posts = await _unitOfWork.Post
                    .GetQueryable(p => topicIds.Contains(p.TopicId))
                    .ToListAsync(cancellationToken);

                var postIds = posts.Select(p => p.Id).ToList();

                var comments = await _unitOfWork.Comment
                    .GetQueryable(c => postIds.Contains(c.PostId))
                    .ToListAsync(cancellationToken);

                var topicSettings = await _unitOfWork.TopicSetting
                    .GetQueryable(ts => topicIds.Contains(ts.TopicId))
                    .ToListAsync(cancellationToken);

                var topicKeywords = await _unitOfWork.TopicKeyWord
                    .GetQueryable(tk => topicIds.Contains(tk.TopicId))
                    .ToListAsync(cancellationToken);

                var topicObjects = await _unitOfWork.TopicObject
                    .GetQueryable(to => topicIds.Contains(to.TopicId))
                    .ToListAsync(cancellationToken);
                
                var topicDataUsages = await _unitOfWork.TopicDataUsage
                    .GetQueryable(tdu => topicIds.Contains(tdu.TopicId))
                    .ToListAsync(cancellationToken);
                await _unitOfWork.TopicDataUsage.DeleteAll(topicDataUsages);

                await _unitOfWork.Comment.DeleteAll(comments);
                await _unitOfWork.Post.DeleteAll(posts);
                await _unitOfWork.TopicSetting.DeleteAll(topicSettings);
                await _unitOfWork.TopicKeyWord.DeleteAll(topicKeywords);
                await _unitOfWork.TopicObject.DeleteAll(topicObjects);
                
                await _unitOfWork.Topic.DeleteAll(topics);
                var result = await _unitOfWork.CommitAsync(cancellationToken);
                transaction.Commit();

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = $"Đã xóa thành công {topics.Count} topic được tạo trước {date:dd/MM/yyyy HH:mm:ss}",
                    Data = topicIds
                };
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = $"Lỗi khi xóa dữ liệu: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}