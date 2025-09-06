using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Posts;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Posts
{
    public class GetPostsNoAuthPaginationCommand : IRequest<PaginationSet<PostViewModel>>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public List<Platform>? Platforms { get; set; }
    }
}