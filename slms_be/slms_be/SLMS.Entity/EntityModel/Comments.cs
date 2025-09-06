using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Entity.EntityModel
{
    [Table("Comments")]
    public class Comments : EntityBase
    {
        [Required]
        public Guid PostId { get; set; }
        public string Content { get; set; }
        public string OriginCommentId { get; set; }
        public Guid? ParentCommentId { get; set; } 
        public string? OriginParentCommentId { get; set; } 
        public string CommentUserName { get; set; }
        public DateTime CommentDate { get; set; }
        public int ReactionCount { get; set; }
        public int ReplyCount { get; set; }
        public string? AuthorImageUrl { get; set; }
        public Sentiment CommentSentimentType { get; set; }
        public virtual Posts Post { get; set; }

        [ForeignKey("ParentCommentId")]
        public virtual Comments? ParentComment { get; set; }

        public virtual ICollection<Comments>? Replies { get; set; }
    }
}
