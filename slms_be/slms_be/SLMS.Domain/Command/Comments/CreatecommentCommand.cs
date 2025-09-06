using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Comments
{
    public class CreatecommentCommand  : IRequest<bool>
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public Guid PostId { get; set; }
        public string Content { get; set; }
        public string OriginCommentId { get; set; }
        public string CommentUserName { get; set; }
        public DateTime CommentDate { get; set; }
        public int ReactionCount { get; set; }
        public int ReplyCount { get; set; }
        public Sentiment CommentSentimentType { get; set; }
    }
}
