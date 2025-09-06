using MediatR;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.Service.Interface.Posts;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Domain.ViewModel.Posts;

namespace SLMS.Domain.Service.Implementation.Posts
{
    public class PostService : IPostService
    {
        private readonly IMediator _mediator;

        public PostService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public async Task<ResponseViewModel> UpdatePost(UpdatePostCommand request)
        {
            return await _mediator.Send(request);
        }
        public async Task<PaginationSet<PostViewModel>> ListingPosts(GetPostsPaginationCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }

        public async Task<ResponseViewModel> GetPostById(GetPostByIdCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<PostViewModel>> ListingPostsNoAuth(GetPostsNoAuthPaginationCommand request)
        {
            try
            {
                return await _mediator.Send(request);
            }
            catch (Exception e)
            {
                throw new ArgumentException(e.ToString());
            }
        }
        public async Task<bool> CreatePost(CreatePostCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
