using MediatR;
using SLMS.Crawl.ViewModel;
using SLMS.Crawler.Command.GeminiPrompt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLMS.Crawler.Command.Gemini
{
    public class GetSentimentCommentCommand 
    {
        public Guid PostId { get; set; }
        public string? Content { get; set; }
        public int? ViewCount { get; set; }
        public int? LikeCount { get; set; }
        public int? CommentCount { get; set; }
        public Dictionary<Guid, PromptComment> CommentMap { get; set; }
        public Guid TopicId { get; set; }
    }
}
