using SLMS.Domain.Command.Comments;
using SLMS.Domain.Command.Posts;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Comments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Interface.Comments
{
    public interface ICommentService
    {
        Task<PaginationSet<CommentViewModel>> GetCommentsByPostId(GetCommentByPostCommand request);
        Task<bool> UpdateComment(UpdateCommentCommand request);
        Task<bool> CreateComment(CreatecommentCommand request);
    }
}
