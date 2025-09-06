using SLMS.Domain.Command.TopicDataUsages;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.TopicDataUsages;

namespace SLMS.Domain.Service.Interface.TopicDataUsages
{
    public interface ITopicDataUsagesService
    {
        Task<PaginationSet<UserDataConsumeViewModel>> GetUserDateConsume(ViewUserDataConsumeCommand command);
        Task<PaginationSet<TopicDataConsumeViewModel>> GetTopicDataConsume(ViewTopicDataConsumeCommand command);
        Task<ResponseViewModel> UpdateUserDataConsumeByIds(UpdateTopicDataUsageCommand command);
    }
}

