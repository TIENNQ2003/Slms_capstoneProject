using MediatR;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Command.Gemini.GeminiGoogle
{
    public class AnalyzeSentimentCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
        public string MainContent { get; set; }
        public Guid TopicId { get; set; }
    }
}