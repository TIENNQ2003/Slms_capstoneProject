using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.Command.Posts
{
    public class UpdatePostCommand :IRequest<ResponseViewModel>
    {
        [Required]
        public Guid Id { get; set; }
        public int? ReactionCount { get; set; }
        public string? ReactionDetail { get; set; }
        public Sentiment? SentimentType { get; set; }
        public MediaEffect? MediaEffectType { get; set; }
        public int? ReshareCount { get; set; }
        public int? CommentCount { get; set; }
        public int? ViewCount { get; set; }
        public string? MediaEffectSummary { get; set; }
    }
}
