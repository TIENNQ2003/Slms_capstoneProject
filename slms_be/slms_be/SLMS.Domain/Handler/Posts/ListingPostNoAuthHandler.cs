using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.Extensions;
using SLMS.Domain.ViewModel.Posts;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel.Topics;

namespace SLMS.Domain.Handler.Posts
{
    public class ListingPostNoAuthHandler : PostBaseHandler, IRequestHandler<GetPostsNoAuthPaginationCommand, PaginationSet<PostViewModel>>
    {
        protected readonly IMapper _mapper;
        public ListingPostNoAuthHandler(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
            _mapper = mapper;
        }

        public async Task<PaginationSet<PostViewModel>> Handle(GetPostsNoAuthPaginationCommand request, CancellationToken cancellationToken)
        {
            request.PageIndex = request.PageIndex == 0 ? 1 : request.PageIndex;
            request.PageSize = request.PageSize == 0 ? 9 : request.PageSize;

            var posts = _unitOfWork.Post.GetQueryable()
                .Where(x => x.IsActive);

            if (request.Platforms != null && request.Platforms.Any())
                posts = posts.Where(x => request.Platforms.Contains(x.PostPlatform));
            posts = posts.OrderByDescending(x => x.CreatedDate);
            var totalCount = await posts.CountAsync(cancellationToken);
            var items = await posts
                .Include(x => x.Object)
                .Include(x => x.Topic)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            // Mapping
            var postViewModels = items.Select(post => new PostViewModel
            {
                Id = post.Id,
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
                PublishDate = post.PublishDate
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
    }
}
