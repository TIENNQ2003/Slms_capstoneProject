using MediatR;
using SLMS.AI.ViewModel;

namespace SLMS.AI.Command.Gemini.GeminiGoogle
{
    public class ExtractContentCommand : IRequest<ResponseViewModel>
    {
        public Guid Id { get; set; }
        public string RawContent { get; set; }
        public Guid TopicId { get; set; }
    }
} 