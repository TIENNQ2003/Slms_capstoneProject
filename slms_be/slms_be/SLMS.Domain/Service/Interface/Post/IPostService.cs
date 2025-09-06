using SLMS.Domain.Command.Objects;
using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.ViewModel.Posts;

namespace SLMS.Domain.Service.Interface.Posts
{
    public interface IPostService
    {
        Task<ResponseViewModel> UpdatePost(UpdatePostCommand request);
        Task<bool> CreatePost(CreatePostCommand request);
        Task<PaginationSet<PostViewModel>> ListingPosts(GetPostsPaginationCommand request);
        Task<PaginationSet<PostViewModel>> ListingPostsNoAuth(GetPostsNoAuthPaginationCommand request);
        Task<ResponseViewModel> GetPostById(GetPostByIdCommand request);
    }
}
