using MediatR;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Service.Interface;
using SLMS.Domain.ViewModel.Topic;
using System.Threading;
using System.Threading.Tasks;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Topics;
using Microsoft.AspNetCore.Http;
using System;

namespace SLMS.Domain.Handler.Topic
{
    public class CreateTopicHandler : TopicBaseHandler, IRequestHandler<CreateTopicCommand, ResponseViewModel>
    {
        public CreateTopicHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext)
        {
        }
        public async Task<ResponseViewModel> Handle(CreateTopicCommand request, CancellationToken cancellationToken) {
            try {
                var currentUserId = GetCurrentUserId();

                var checkTopic = await _unitOfWork.Topic
                    .GetQueryable(t => t.Name.ToLower() == request.Name.ToLower()
                                       && t.CreatedBy.ToString() == currentUserId
                                       && t.IsActive)
                    .AnyAsync(cancellationToken);

                if (checkTopic) {
                    return new ResponseViewModel {
                        StatusCode = "422",
                        Message = "Topic này đã tồn tại cho người dùng hiện tại",
                        Data = request
                    };
                }

                if (request.KeywordsList == null || request.KeywordsList.Count == 0) {
                    return new ResponseViewModel {
                        StatusCode = "400",
                        Message = "Topic phải có ít nhất 1 keyword",
                        Data = null
                    };
                }

                if (request.KeywordsList.Any(k => string.IsNullOrWhiteSpace(k) || k.Length > 100)) {
                    return new ResponseViewModel {
                        StatusCode = "400",
                        Message = "Keyword không hợp lệ (rỗng hoặc dài quá 100 ký tự)",
                        Data = null
                    };
                }

                if (request.SearchType == 1 && (request.ObjectIds == null || request.ObjectIds.Count == 0)) {
                    return new ResponseViewModel {
                        StatusCode = "400",
                        Message = "Vui lòng chọn ít nhất một đối tượng",
                        Data = null
                    };
                }

                var topic = new Topics {
                    UserId = Guid.Parse(currentUserId),
                    Name = request.Name,
                    LastCrawlDate = DateTime.UtcNow,
                    SearchType = request.SearchType,
                    CrawlDateFrom = request.CrawlDateFrom,
                    UpdatedDate = DateTime.Now,
                    IsAutoCrawler = request.IsAutoCrawler,
                    Status = StatusCrawling.Pending,
                };

                _unitOfWork.Topic.Insert(topic);

                if (request.ObjectIds != null && request.ObjectIds.Count > 0) {
                    var topicObjects = request.ObjectIds.Select(objectId => new TopicObjects {
                        Id = Guid.NewGuid(),
                        TopicId = topic.Id,
                        ObjectId = objectId
                    }).ToList();

                    _unitOfWork.TopicObject.Insert(topicObjects);
                }

                var topicKeywords = request.KeywordsList.Select(keyword => new TopicKeyWords {
                    Id = Guid.NewGuid(),
                    TopicId = topic.Id,
                    Keywords = keyword
                }).ToList();

                _unitOfWork.TopicKeyWord.Insert(topicKeywords);

                if (request.SettingsList != null && request.SettingsList.Count > 0) {
                    var topicSettings = request.SettingsList.Select(setting => new TopicSettings {
                        Id = Guid.NewGuid(),
                        TopicId = topic.Id,
                        CrawlTime = setting.CrawlTime,
                        LastCrawlTime = DateTime.UtcNow.TimeOfDay
                    }).ToList();

                    _unitOfWork.TopicSetting.Insert(topicSettings);
                }

                var result = await _unitOfWork.CommitAsync(cancellationToken);
                if (result > 0) {
                    var retrievedTopicObjects = await _unitOfWork.TopicObject
                        .GetQueryable(to => to.TopicId == topic.Id && to.IsActive)
                        .Select(to => to.ObjectId)
                        .ToListAsync(cancellationToken);

                    var retrievedTopicKeywords = await _unitOfWork.TopicKeyWord
                        .GetQueryable(tk => tk.TopicId == topic.Id && tk.IsActive)
                        .Select(tk => new TopicKeywordResponseViewModel { Id = tk.Id, Keyword = tk.Keywords })
                        .ToListAsync(cancellationToken);

                    var retrievedTopicSettings = await _unitOfWork.TopicSetting
                        .GetQueryable(ts => ts.TopicId == topic.Id && ts.IsActive)
                        .Select(ts => new TopicSettingViewModel { Id = ts.Id, CrawlTime = ts.CrawlTime, LastCrawlTime = ts.LastCrawlTime })
                        .ToListAsync(cancellationToken);

                    return new ResponseViewModel {
                        StatusCode = "200",
                        Message = "Thêm thành công",
                        Data = new TopicViewModel {
                            Id = topic.Id,
                            Name = topic.Name,
                            CreatedDate = topic.CreatedDate,
                            LastCrawlDate = topic.LastCrawlDate,
                            SearchType = topic.SearchType,
                            CrawlDateFrom = topic.CrawlDateFrom,
                            ObjectIds = retrievedTopicObjects,
                            KeywordsList = retrievedTopicKeywords,
                            SettingsList = retrievedTopicSettings
                        }
                    };
                }

                return new ResponseViewModel {
                    StatusCode = "400",
                    Message = "Thêm thất bại",
                    Data = null
                };
            }
            catch (Exception)
            {
                return Error("Lỗi máy chủ, vui lòng thử lại sau.");
            }
        }
    }
} 