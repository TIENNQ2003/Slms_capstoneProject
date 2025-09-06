using MediatR;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Handler.Objects;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.ViewModel.Posts;
using SLMS.Domain.Extensions;
using SLMS.Domain.ViewModel.Topics;
using AutoMapper;
using SLMS.Entity.EntityModel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace SLMS.Domain.Handler.Posts
{
    public class ListingPostHandler : PostBaseHandler, IRequestHandler<GetPostsPaginationCommand, PaginationSet<PostViewModel>>
    {
        protected readonly IMapper _mapper;
        public ListingPostHandler(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
            _mapper = mapper;
        }

        public async Task<PaginationSet<PostViewModel>> Handle(GetPostsPaginationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                if (string.IsNullOrEmpty(currentUserId))
                {
                    throw new UnauthorizedAccessException();
                }
                request.PageIndex = request.PageIndex == 0 ? 1 : request.PageIndex;
                request.PageSize = request.PageSize == 0 ? 9 : request.PageSize;

                var posts = _unitOfWork.Post.GetQueryable()
                    .Where(x => x.IsActive);

                if (!string.IsNullOrEmpty(currentUserId))
                {
                    var topicIdsOfUser = _unitOfWork.Topic.GetQueryable()
                        .Where(x => x.UserId.ToString() == currentUserId)
                        .Select(x => x.Id);

                    posts = posts.Where(x => topicIdsOfUser.Contains(x.TopicId));
                }

                if (request.TopicIds != null && request.TopicIds.Any())
                    posts = posts.Where(x => request.TopicIds.Contains(x.TopicId));

                if (request.ObjectIds != null && request.ObjectIds.Any())
                    posts = posts.Where(x => x.ObjectId.HasValue && request.ObjectIds.Contains(x.ObjectId.Value));

                if (request.Platforms != null && request.Platforms.Any())
                    posts = posts.Where(x => request.Platforms.Contains(x.PostPlatform));

                if (request.Sentiments != null && request.Sentiments.Any())
                    posts = posts.Where(x => x.SentimentType.HasValue && request.Sentiments.Contains(x.SentimentType.Value));

                if (request.MediaEffects != null && request.MediaEffects.Any())
                    posts = posts.Where(x => x.MediaEffectType.HasValue && request.MediaEffects.Contains(x.MediaEffectType.Value));
                if (request.MediaCrises != null && request.MediaCrises.Any())
                    posts = posts.Where(x => x.MediaCrisisType.HasValue && request.MediaCrises.Contains(x.MediaCrisisType.Value));

                if (!string.IsNullOrWhiteSpace(request.SearchTitle))
                    posts = posts.Where(x => x.Title.ToLower().Contains(request.SearchTitle.ToLower()));

                if (request.FromDate.HasValue && request.ToDate.HasValue)
                {
                    posts = posts.Where(x => x.PublishDate >= request.FromDate.Value && x.PublishDate <= request.ToDate.Value);
                }
                else if (request.FromDate.HasValue)
                {
                    posts = posts.Where(x => x.PublishDate >= request.FromDate.Value);
                }
                else if (request.ToDate.HasValue)
                {
                    posts = posts.Where(x => x.PublishDate <= request.ToDate.Value);
                }

                var validSortFields = new[] { "Title", "PublishDate", "ReactionCount", "UpdatedDate" };
                var sortField = string.IsNullOrWhiteSpace(request.SortField) ? "PublishDate" : request.SortField;
                var sortOrder = string.IsNullOrWhiteSpace(request.SortOrder) ? "desc" : request.SortOrder.ToLower();

                if (validSortFields.Contains(sortField))
                {
                    posts = sortOrder == "asc"
                        ? posts.OrderByDynamic(sortField, true)
                        : posts.OrderByDynamic(sortField, false);
                }
                else
                {
                    posts = posts.OrderByDescending(x => x.PublishDate);
                }

                var totalCount = await posts.CountAsync(cancellationToken);
                var items = await posts
                    .Include(x => x.Object)
                    .Include(x => x.Topic)
                    .Skip((request.PageIndex - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                var postViewModels = items.Select(post => new PostViewModel
                {
                    Id = post.Id,
                    ObjectId = post.ObjectId,
                    Object = _mapper.Map<ObjectViewModel>(post.Object),
                    TopicId = post.TopicId,
                    Topic = _mapper.Map<TopicViewModel>(post.Topic),
                    Title = post.Title,
                    AuthorImageUrl = post.AuthorImageUrl,
                    Content = post.Content,
                    SummaryContent = post.SummaryContent,
                    ReactionCount = post.ReactionCount,
                    ViewCount = post.ViewCount,
                    CommentCount = post.CommentCount,
                    MediaEffectSummary = post.MediaEffectSummary,
                    MediaEffectType = post.MediaEffectType,
                    MediaCrisisType = post.MediaCrisisType,
                    ReshareCount = post.ReshareCount,
                    ReactionDetail = post.ReactionDetail,
                    OriginUrl = post.OriginUrl,
                    OriginPostId = post.OriginPostId,
                    SentimentType = post.SentimentType,
                    PostPlatform = post.PostPlatform,
                    PublishDate = post.PublishDate,
                    IsActive = post.IsActive,
                    CreatedBy = post.CreatedBy,
                }).ToList();

                return new PaginationSet<PostViewModel>
                {
                    PageIndex = request.PageIndex,
                    Count = postViewModels.Count,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
                    Items = postViewModels
                };
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Có lỗi đã xảy ra khi lấy bài viết.");
            }
        }
    }
}
