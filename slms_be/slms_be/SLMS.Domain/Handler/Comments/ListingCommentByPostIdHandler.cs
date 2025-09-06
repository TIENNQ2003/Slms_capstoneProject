using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.Comments;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.Extensions;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Comments;
using SLMS.Domain.ViewModel.Posts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Comments
{
    public class ListingCommentByPostIdHandler : CommentBaseHandler, IRequestHandler<GetCommentByPostCommand, PaginationSet<CommentViewModel>>
    {
        public ListingCommentByPostIdHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<PaginationSet<CommentViewModel>> Handle(GetCommentByPostCommand request, CancellationToken cancellationToken)
        {
            request.PageIndex = request.PageIndex == 0 ? 1 : request.PageIndex;
            request.PageSize = request.PageSize == 0 ? 10 : request.PageSize;

            // 1. Query chính để lấy parent comments (không phải reply)
            var parentCommentsQuery = _unitOfWork.Comment.GetQueryable()
                .Where(x => x.IsActive && x.PostId == request.PostId && x.ParentCommentId == null);

            // 2. Áp dụng filter sentiment nếu có
            if (request.CommentSentiment.HasValue)
            {
                parentCommentsQuery = parentCommentsQuery.Where(x => x.CommentSentimentType == request.CommentSentiment.Value);
            }


            // 3. Lấy thông tin media effect summary từ post
            var post = await _unitOfWork.Post.GetQueryable()
                .FirstOrDefaultAsync(p => p.Id == request.PostId, cancellationToken);
            var mediaEffectSummary = post?.MediaEffectSummary;

            // 4. Xác định sort field và order
            var validSortFields = new[] { "CommentDate", "ReactionCount" };
            var sortField = string.IsNullOrWhiteSpace(request.SortField) ? "CommentDate" : request.SortField;
            var sortOrder = string.IsNullOrWhiteSpace(request.SortOrder) ? "desc" : request.SortOrder.ToLower();

            // 5. Áp dụng sorting
            IQueryable<SLMS.Entity.EntityModel.Comments> sortedQuery = sortField switch
            {
                "CommentDate" => sortOrder == "asc"
                    ? parentCommentsQuery.OrderBy(x => x.CommentDate)
                    : parentCommentsQuery.OrderByDescending(x => x.CommentDate),
                "ReactionCount" => sortOrder == "asc"
                    ? parentCommentsQuery.OrderBy(x => x.ReactionCount)
                    : parentCommentsQuery.OrderByDescending(x => x.ReactionCount),
                _ => parentCommentsQuery.OrderByDescending(x => x.CommentDate)
            };

            // 6. Lấy tổng số parent comments (cho pagination)
            var totalCount = await sortedQuery.CountAsync(cancellationToken);

            // 7. Tính toán TotalPages
            var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);

            // 8. Áp dụng phân trang và thực thi query
            var pagedParents = await sortedQuery
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            // 9. Lấy tất cả comment IDs của parent comments đã phân trang
            List<Guid> parentIds = pagedParents.Select(x => x.Id).ToList();

            // 10. Lấy tất cả replies cho các parent comments này trong một query
            var allReplies = await _unitOfWork.Comment.GetQueryable()
      .Where(x => x.IsActive && x.ParentCommentId.HasValue && parentIds.Contains(x.ParentCommentId.Value))
      .ToListAsync(cancellationToken);

            // ✅ 11. Tính tổng comment + reply cho toàn post
            var allCommentsCount = await _unitOfWork.Comment.GetQueryable()
                .Where(x => x.IsActive && x.PostId == request.PostId)
                .CountAsync(cancellationToken);

            // 12. Tạo view models (gán TotalComment vào từng comment)
            var result = pagedParents.Select(parent => new CommentViewModel
            {
                Id = parent.Id,
                PostId = parent.PostId,
                Content = parent.Content,
                OriginCommentId = parent.OriginCommentId,
                CommentUserName = parent.CommentUserName,
                CommentDate = parent.CommentDate,
                ReactionCount = parent.ReactionCount,
                ReplyCount = parent.ReplyCount,
                MediaEffectSummary = mediaEffectSummary,
                CommentSentimentType = parent.CommentSentimentType,
                ParentCommentId = parent.ParentCommentId,
                AuthorImageUrl = parent.AuthorImageUrl,
                TotalComments = allCommentsCount,
                Replies = allReplies
                    .Where(x => x.ParentCommentId == parent.Id)
                    .Select(reply => new CommentViewModel
                    {
                        Id = reply.Id,
                        PostId = reply.PostId,
                        Content = reply.Content,
                        OriginCommentId = reply.OriginCommentId,
                        CommentUserName = reply.CommentUserName,
                        CommentDate = reply.CommentDate,
                        ReactionCount = reply.ReactionCount,
                        ReplyCount = reply.ReplyCount,
                        CommentSentimentType = reply.CommentSentimentType,
                        ParentCommentId = reply.ParentCommentId,
                        AuthorImageUrl = reply.AuthorImageUrl
                    })
                    .ToList()
            }).ToList();

            return new PaginationSet<CommentViewModel>
            {
                PageIndex = request.PageIndex,
                Count = result.Count,
                TotalPages = totalPages,
                TotalCount = totalCount,
                Items = result
            };
        }

    }
}