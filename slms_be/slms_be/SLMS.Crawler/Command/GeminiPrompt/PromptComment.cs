using MediatR;
using SLMS.Crawl.ViewModel.GeminiPrompt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Command.GeminiPrompt
{
    public class SentimentCommentPromptCommand : IRequest<SentimentCommentPromptViewModel>
    {
        public string? Content { get; set; }
        public int? ViewCount { get; set; }
        public int? LikeCount { get; set; }
        public int? CommentCount { get; set; }
        public List<PromptComment> Comments { get; set; }
    }

    public class PromptComment
    {
        public Guid Id { get; set; }
        public string Content { get; set; }
        public int ReactionCount { get; set; }
    }
}