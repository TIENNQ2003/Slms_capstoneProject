using SLMS.Domain.ViewModel.Objects;
using SLMS.Domain.ViewModel.Topics;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Domain.ViewModel.Posts
{
    public class PostViewModel
    {
        [Required]
        public Guid Id { get; set; }
        public Guid? ObjectId { get; set; }
        public Guid TopicId { get; set; }
        public string? Title { get; set; }
        public string? AuthorImageUrl { get; set; }  
        public string? Content { get; set; }
        public string? SummaryContent { get; set; }
        public int? ReactionCount { get; set; }
        public string? ReactionDetail { get; set; }
        public string? OriginUrl { get; set; }
        public string? OriginPostId { get; set; }
        public Sentiment? SentimentType { get; set; }
        public Platform? PostPlatform { get; set; }
        public MediaEffect? MediaEffectType { get; set; }
        public MediaCrisis? MediaCrisisType { get; set; }
        public int? ReshareCount { get; set; }
        public int? CommentCount { get; set; }
        public int? ViewCount { get; set; }
        public string? MediaEffectSummary { get; set; }
        public DateTime? PublishDate { get; set; }
        public ObjectViewModel Object { get; set; }
        public TopicViewModel Topic { get; set; }
        [Required]
        public bool IsActive { get; set; }
        public Guid CreatedBy { get; set; }
    }
}