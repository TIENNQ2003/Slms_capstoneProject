using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Comments
{
    public class CommentViewModel
    {
        [Required]
        public Guid Id { get; set; }
        public Guid PostId { get; set; }
        public string Content { get; set; }
        public string OriginCommentId { get; set; }
        public Guid? ParentCommentId { get; set; }
        public string CommentUserName { get; set; }
        public DateTime CommentDate { get; set; }
        public int ReactionCount { get; set; }
        public int ReplyCount { get; set; }
        public string AuthorImageUrl { get; set; }
        public Sentiment CommentSentimentType { get; set; }
        public string? MediaEffectSummary { get; set; }
        public int? TotalComments { get; set; }
        public List<CommentViewModel>? Replies { get; set; } 
    }
}
