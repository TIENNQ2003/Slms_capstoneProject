using MediatR;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Service.Interface;
using SLMS.Domain.ViewModel.Topic;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.ViewModel.Topics;
using Microsoft.AspNetCore.Http;

namespace SLMS.Domain.Handler.Topic
{
    public class GetTopicByIdHandler : TopicBaseHandler, IRequestHandler<GetTopicByIdQuery, TopicViewModel>
    {
        public GetTopicByIdHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        public async Task<TopicViewModel> Handle(GetTopicByIdQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = GetCurrentUserId();
            var topic = await _unitOfWork.Topic.GetQueryable(t => t.Id == request.Id && t.IsActive && t.CreatedBy.ToString() == currentUserId).FirstOrDefaultAsync(cancellationToken);

            if (topic == null)
            {
                return null;
            }

            return new TopicViewModel
            {
                Id = topic.Id,
                Name = topic.Name,
                CreatedDate = topic.CreatedDate,
                LastCrawlDate = topic.LastCrawlDate,
                UpdatedDate = topic.UpdatedDate,
                SearchType = topic.SearchType,
                CrawlDateFrom = topic.CrawlDateFrom,
                ObjectIds = await _unitOfWork.TopicObject
                                            .GetQueryable(to => to.TopicId == topic.Id && to.IsActive)
                                            .Select(to => to.ObjectId)
                                            .ToListAsync(cancellationToken),
                KeywordsList = await _unitOfWork.TopicKeyWord
                                             .GetQueryable(tk => tk.TopicId == topic.Id && tk.IsActive)
                                             .Select(tk => new TopicKeywordResponseViewModel { Id = tk.Id, Keyword = tk.Keywords })
                                             .ToListAsync(cancellationToken),
                SettingsList = await _unitOfWork.TopicSetting
                                             .GetQueryable(ts => ts.TopicId == topic.Id && ts.IsActive)
                                             .Select(ts => new TopicSettingViewModel { Id = ts.Id, CrawlTime = ts.CrawlTime })
                                             .ToListAsync(cancellationToken)
            };
        }
    }
} 