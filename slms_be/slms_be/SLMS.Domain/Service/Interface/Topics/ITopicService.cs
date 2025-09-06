using SLMS.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.ViewModel.Topics;

namespace SLMS.Domain.Service.Interface.Topics
{
    public interface ITopicService
    {
        Task<TopicViewModel> GetTopicByIdAsync(Guid id);
        Task<PaginationSet<TopicViewModel>> ListingTopics(GetTopicsPaginationCommand query);
        Task<ResponseViewModel> CreateTopicAsync(CreateTopicCommand createModel);
        Task<ResponseViewModel> UpdateTopicAsync(UpdateTopicCommand updateModel);
        Task<bool> DeleteTopicAsync(DeleteTopicCommand request);
        Task<ResponseViewModel> ClearTopicByIdsAsync(ClearTopicByIdsCommand request);
        Task<ResponseViewModel> ClearTopicByCreateBeforeAsync(ClearTopicByCreatedDateBefore request);
    }
} 