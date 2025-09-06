using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using System.Collections.Generic;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Topics;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.Command.Topic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SLMS.Domain.Handler.Topic
{
    public class ClearTopicByIdsHandler : TopicBaseHandler, IRequestHandler<ClearTopicByIdsCommand, ResponseViewModel>
    {
        public ClearTopicByIdsHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext)
            : base(unitOfWork, httpContext)
        {
        }

        public async Task<ResponseViewModel> Handle(ClearTopicByIdsCommand request, CancellationToken cancellationToken)
        {
            var topicIds = request.TopicIds?.Where(id => id != Guid.Empty).Distinct().ToList();

            if (topicIds == null || !topicIds.Any())
            {
                return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Danh sách TopicId rỗng hoặc không hợp lệ.",
                    Data = null
                };
            }

            using var transaction = _unitOfWork.BeginTransactionScope();
            try
            {
                // 1. Bài viết và bình luận
                var posts = await _unitOfWork.Post
                    .GetQueryable(p => topicIds.Contains(p.TopicId))
                    .ToListAsync(cancellationToken);

                var postIds = posts.Select(p => p.Id).ToList();

                var comments = await _unitOfWork.Comment
                    .GetQueryable(c => postIds.Contains(c.PostId))
                    .ToListAsync(cancellationToken);

                // 2. Dữ liệu liên quan
                var topicSettings = await _unitOfWork.TopicSetting
                    .GetQueryable(ts => topicIds.Contains(ts.TopicId))
                    .ToListAsync(cancellationToken);

                var topicKeywords = await _unitOfWork.TopicKeyWord
                    .GetQueryable(tk => topicIds.Contains(tk.TopicId))
                    .ToListAsync(cancellationToken);

                var topicObjects = await _unitOfWork.TopicObject
                    .GetQueryable(to => topicIds.Contains(to.TopicId))
                    .ToListAsync(cancellationToken);

                var topics = await _unitOfWork.Topic
                    .GetQueryable(t => topicIds.Contains(t.Id))
                    .ToListAsync(cancellationToken);
                var topicDataUsages = await _unitOfWork.TopicDataUsage
                    .GetQueryable(tdu => topicIds.Contains(tdu.TopicId))
                    .ToListAsync(cancellationToken);

                // 3. Xoá theo thứ tự an toàn
                await _unitOfWork.Comment.DeleteAll(comments);
                await _unitOfWork.Post.DeleteAll(posts);
                await _unitOfWork.TopicSetting.DeleteAll(topicSettings);
                await _unitOfWork.TopicKeyWord.DeleteAll(topicKeywords);
                await _unitOfWork.TopicObject.DeleteAll(topicObjects);
                await _unitOfWork.TopicDataUsage.DeleteAll(topicDataUsages);
                await _unitOfWork.Topic.DeleteAll(topics);

                // 4. Lưu thay đổi
                var result = await _unitOfWork.CommitAsync(cancellationToken);
                transaction.Commit();

                return new ResponseViewModel
                {
                    StatusCode =  "200",
                    Message = $"Đã xóa thành công {topics.Count} topic và dữ liệu liên quan.",
                    Data = topicIds
                };
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = $"Đã xảy ra lỗi trong quá trình xóa: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}
