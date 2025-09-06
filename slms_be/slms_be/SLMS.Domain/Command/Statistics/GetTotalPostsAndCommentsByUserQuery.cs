using MediatR;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;

namespace SLMS.Domain.Command.Statistics
{
    public class GetTotalPostsAndCommentsByUserQuery : IRequest<ResponseViewModel>
    {
        public Guid? TopicId { get; set; }
        public DateTime? FromDate { get; set; } = DateTime.UtcNow.AddDays(-30);
        public DateTime? ToDate { get; set; } = DateTime.UtcNow;
        public Platform? Platform { get; set; }

    }
} 