using SLMS.AI.Command.GeminiPrompt;

namespace SLMS.AI.Command.Gemini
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
