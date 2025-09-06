using MediatR;
using SLMS.Domain.Command.Topic;
using SLMS.Domain.Service.Interface;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Entity.EntityModel;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.ViewModel.Topics;
using Microsoft.AspNetCore.Http;
using SLMS.Domain.ViewModel;
using System;

namespace SLMS.Domain.Handler.Topic {
    public class UpdateTopicHandler : TopicBaseHandler, IRequestHandler<UpdateTopicCommand, ResponseViewModel> {
        public UpdateTopicHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext) : base(unitOfWork, httpContext) {
        }

        public async Task<ResponseViewModel> Handle(UpdateTopicCommand request, CancellationToken cancellationToken) {
            try {
                var currentUserId = GetCurrentUserId();
                var checkTopic = await CheckTopicExistByID(request.Id);
                if (!checkTopic) {
                    return new ResponseViewModel {
                        StatusCode = "404",
                        Message = "Chuyên đề không tồn tại",
                        Data = request
                    };
                }
                var normalizedName = request.Name.Trim().ToLower();

                var isDuplicate = await _unitOfWork.Topic.CheckExist(
                    x => x.Name.ToLower() == normalizedName &&
                         x.IsActive &&
                         x.Id != request.Id &&
                         x.CreatedBy.ToString() == currentUserId
                );
                if (isDuplicate) {
                    return new ResponseViewModel {
                        StatusCode = "422",
                        Message = "Tên chuyên đề đã tồn tại",
                        Data = request
                    };
                }
                var topicToUpdate = await _unitOfWork.Topic.GetById(request.Id);
                if (topicToUpdate == null || topicToUpdate.CreatedBy.ToString() != currentUserId) {
                    return new ResponseViewModel {
                        StatusCode = "403",
                        Message = "Không có quyền cập nhật chuyên đề này",
                        Data = request
                    };
                }

                if (topicToUpdate.Status == StatusCrawling.Running) {
                    return new ResponseViewModel {
                        StatusCode = "409",
                        Message = "Chuyên đề đang được xử lý, không thể cập nhật",
                        Data = request
                    };
                }

                if (request.KeywordsList == null || !request.KeywordsList.Any() ||
                    request.KeywordsList.Any(k => string.IsNullOrWhiteSpace(k.Keyword) || k.Keyword.Length > 100)) {
                    return new ResponseViewModel {
                        StatusCode = "422",
                        Message = "Phải có ít nhất 1 từ khóa hợp lệ (không rỗng, <= 100 ký tự)",
                        Data = request
                    };
                }

                if (request.SearchType == 1 && (request.ObjectIds == null || !request.ObjectIds.Any())) {
                    return new ResponseViewModel {
                        StatusCode = "422",
                        Message = "Phải có ít nhất 1 object khi tìm kiếm theo đối tượng",
                        Data = request
                    };
                }


                topicToUpdate.Name = request.Name;
                topicToUpdate.UpdatedDate = DateTime.UtcNow;
                topicToUpdate.SearchType = request.SearchType;
                topicToUpdate.CrawlDateFrom = request.CrawlDateFrom;
                topicToUpdate.IsAutoCrawler = request.IsAutoCrawler;

                var existingTopicObjects = await _unitOfWork.TopicObject.GetQueryable(to => to.TopicId == topicToUpdate.Id).ToListAsync(cancellationToken);
                var newObjectIds = request.ObjectIds ?? new List<Guid>();

                foreach (var existingObject in existingTopicObjects) {
                    if (!newObjectIds.Contains(existingObject.ObjectId) && existingObject.IsActive) {
                        existingObject.IsActive = false;
                        _unitOfWork.TopicObject.Update(existingObject);
                    }
                }

                foreach (var newObjectId in newObjectIds) {
                    var existing = existingTopicObjects.FirstOrDefault(to => to.ObjectId == newObjectId);
                    if (existing == null) {
                        _unitOfWork.TopicObject.Insert(new TopicObjects {
                            Id = Guid.NewGuid(),
                            TopicId = topicToUpdate.Id,
                            ObjectId = newObjectId,
                            IsActive = true
                        });
                    }
                    else if (!existing.IsActive) {
                        existing.IsActive = true;
                        _unitOfWork.TopicObject.Update(existing);
                    }
                }

                var existingTopicKeywords = await _unitOfWork.TopicKeyWord.GetQueryable(tk => tk.TopicId == topicToUpdate.Id).ToListAsync(cancellationToken);
                var newKeywordsList = request.KeywordsList ?? new List<UpdateTopicKeywordViewModel>();
                var newKeywordIds = new HashSet<Guid>(newKeywordsList.Where(k => k.Id.HasValue).Select(k => k.Id.Value));

                foreach (var newKeywordDto in newKeywordsList) {
                    if (newKeywordDto.Id == null) {
                        _unitOfWork.TopicKeyWord.Insert(new TopicKeyWords {
                            Id = Guid.NewGuid(),
                            TopicId = topicToUpdate.Id,
                            Keywords = newKeywordDto.Keyword,
                            IsActive = true
                        });
                    }
                    else {
                        var existingKeyword = existingTopicKeywords.FirstOrDefault(tk => tk.Id == newKeywordDto.Id.Value);
                        if (existingKeyword != null) {
                            existingKeyword.Keywords = newKeywordDto.Keyword;
                            existingKeyword.IsActive = true;
                            _unitOfWork.TopicKeyWord.Update(existingKeyword);
                        }
                    }
                }

                foreach (var existingKeyword in existingTopicKeywords) {
                    if (!newKeywordIds.Contains(existingKeyword.Id) && existingKeyword.IsActive) {
                        existingKeyword.IsActive = false;
                        _unitOfWork.TopicKeyWord.Update(existingKeyword);
                    }
                }

                var existingTopicSettings = await _unitOfWork.TopicSetting.GetQueryable(ts => ts.TopicId == topicToUpdate.Id).ToListAsync(cancellationToken);
                var newSettingsList = request.SettingsList ?? new List<TopicSettingViewModel>();
                var newSettingIds = new HashSet<Guid>(newSettingsList.Where(s => s.Id.HasValue).Select(s => s.Id.Value));

                foreach (var newSettingDto in newSettingsList) {
                    if (newSettingDto.Id == null) {
                        _unitOfWork.TopicSetting.Insert(new TopicSettings {
                            Id = Guid.NewGuid(),
                            TopicId = topicToUpdate.Id,
                            CrawlTime = newSettingDto.CrawlTime,
                            LastCrawlTime = DateTime.UtcNow.TimeOfDay,
                            IsActive = true
                        });
                    }
                    else {
                        var existingSetting = existingTopicSettings.FirstOrDefault(ts => ts.Id == newSettingDto.Id.Value);
                        if (existingSetting != null) {
                            existingSetting.CrawlTime = newSettingDto.CrawlTime;
                            existingSetting.IsActive = true;
                            _unitOfWork.TopicSetting.Update(existingSetting);
                        }
                    }
                }

                foreach (var existingSetting in existingTopicSettings) {
                    if (!newSettingIds.Contains(existingSetting.Id) && existingSetting.IsActive) {
                        existingSetting.IsActive = false;
                        _unitOfWork.TopicSetting.Update(existingSetting);
                    }
                }

                _unitOfWork.Topic.Update(topicToUpdate);
                var result = await _unitOfWork.CommitAsync(cancellationToken);
                if (result > 0) {
                    return new ResponseViewModel {
                        StatusCode = "200",
                        Message = "Cập nhật thành công",
                        Data = request
                    };
                }
                else {
                    return new ResponseViewModel {
                        StatusCode = "400",
                        Message = "Cập nhật thất bại",
                        Data = request
                    };
                }
            }
            catch (Exception)
            {
                return Error("Lỗi máy chủ, vui lòng thử lại sau.");
            }
        }
    }
}