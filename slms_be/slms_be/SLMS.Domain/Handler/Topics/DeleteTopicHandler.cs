using MediatR;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Service.Interface;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System;
using SLMS.Entity.EntityModel;

namespace SLMS.Domain.Handler.Topic
{
    public class DeleteTopicHandler : TopicBaseHandler, IRequestHandler<DeleteTopicCommand, bool>
    {
        public DeleteTopicHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        public async Task<bool> Handle(DeleteTopicCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                bool anyDeleted = false;
                foreach (var topicId in request.Ids)
                {
                    var checkTopic = await CheckTopicExistByID(topicId);
                    if (!checkTopic)
                        continue;
                    var topicToDelete = await _unitOfWork.Topic.GetById(topicId);
                    if (topicToDelete == null || topicToDelete.CreatedBy.ToString() != currentUserId)
                        continue;

                    if (topicToDelete.Status == StatusCrawling.Running)
                        continue;

                    topicToDelete.IsActive = false;
                    topicToDelete.DeletedDate = DateTime.Now;

                    var topicObjects = await _unitOfWork.TopicObject.GetQueryable(to => to.TopicId == topicId && to.IsActive).ToListAsync(cancellationToken);
                    foreach (var obj in topicObjects)
                    {
                        obj.IsActive = false;
                        _unitOfWork.TopicObject.Update(obj);
                    }

                    var topicSettings = await _unitOfWork.TopicSetting.GetQueryable(ts => ts.TopicId == topicId && ts.IsActive).ToListAsync(cancellationToken);
                    foreach (var setting in topicSettings)
                    {
                        setting.IsActive = false;
                        _unitOfWork.TopicSetting.Update(setting);
                    }

                    var topicKeywords = await _unitOfWork.TopicKeyWord.GetQueryable(tk => tk.TopicId == topicId && tk.IsActive).ToListAsync(cancellationToken);
                    foreach (var keyword in topicKeywords)
                    {
                        keyword.IsActive = false;
                        _unitOfWork.TopicKeyWord.Update(keyword);
                    }

                    _unitOfWork.Topic.Update(topicToDelete);
                    anyDeleted = true;
                }
                if (anyDeleted)
                    return await _unitOfWork.CommitAsync(cancellationToken) > 0;
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
} 