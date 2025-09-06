using MediatR;
using SLMS.Domain.Command.Comments;
using SLMS.Domain.Service.Interface.Comments;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Comments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Implementation.Comments
{
    public class CommentService : ICommentService
    {
        private readonly IMediator _mediator;

        public CommentService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<bool> CreateComment(CreatecommentCommand request)
        {
            return await _mediator.Send(request);
        }

        public async Task<PaginationSet<CommentViewModel>> GetCommentsByPostId(GetCommentByPostCommand request)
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

        public async Task<bool> UpdateComment(UpdateCommentCommand request)
        {
            return await _mediator.Send(request);
        }
    }
}
