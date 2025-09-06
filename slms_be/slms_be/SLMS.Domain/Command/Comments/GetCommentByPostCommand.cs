using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Comments;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Comments
{
    public class GetCommentByPostCommand : IRequest<PaginationSet<CommentViewModel>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public Guid? PostId { get; set; }
        public Sentiment? CommentSentiment { get; set; }
        public string? SortField { get; set; }
        public string? SortOrder { get; set; }
    }
}
