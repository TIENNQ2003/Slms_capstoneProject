namespace SLMS.AI.Command.Gemini
{
    public class GetSentimentPostCommand
    {
        public List<PostPromptCommand.PostPromptCommand> ListPostPromptCommand { get; set; }
        public Guid TopicId { get; set; }
    }
}
