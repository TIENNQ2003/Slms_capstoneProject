using MediatR;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Helper.Facebook;
using SLMS.Domain.Helper.Url;
using SLMS.Domain.ViewModel;
using SLMS.Entity.EntityModel;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using SLMS.Domain.Helper.ApiKey;

namespace SLMS.Domain.Handler.Objects
{
    public class UpdateObjectHandler : ObjectBaseHandler, IRequestHandler<UpdateObjectCommand, ResponseViewModel>
    {
        private readonly HttpClient _httpClient;
        public UpdateObjectHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings, IOptions<TiktokApiSettings> tiktokApiSettings, HttpClient httpClient) : base(unitOfWork, httpContext, apiKeyApiSettings, tiktokApiSettings, httpClient)
        {
        }
        public async Task<ResponseViewModel> Handle(UpdateObjectCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var checkObject = await CheckObjectExistByID(request.Id);
                if (!checkObject)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Đối tượng không tồn tại",
                        Data = request
                    };
                }
                var objectEntity = await _unitOfWork.Object.GetById(request.Id);
                bool isNameChanged = objectEntity.Name != request.Name;
                bool isUrlChanged = objectEntity.Url != request.Url;
                if(isUrlChanged && isNameChanged)
                {
                    var checkObjectValid = await CheckObjectExist(request.Name, request.Url, request.ObjectPlatform);
                    if (!checkObjectValid)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "422",
                            Message = "Đối tượng này đã tồn tại",
                            Data = request
                        };
                    }
                }
                if (request.ObjectPlatform == Platform.Tiktok && isUrlChanged)
                {
                    var securityObjectId = await getSecurityObjectId(request.Url);
                    if (securityObjectId == null)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "400",
                            Message = "Đường dẫn không hợp lệ",
                            Data = request
                        };
                    }
                    request.SecObjectId = securityObjectId;
                }

                var isValidateObject = await CheckValidateUrl(request.Url, request.ObjectPlatform);
                if (!isValidateObject)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Đường dẫn không hợp lệ",
                        Data = request
                    };
                }

                var objectToUpdate = await _unitOfWork.Object.GetById(request.Id);
                var topicToCheck = await _unitOfWork.Topic.GetQueryable()
                .FirstOrDefaultAsync(x => x.Status == StatusCrawling.Running && x.UserId == objectToUpdate.UserId);
                if (topicToCheck != null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Bạn không thể cập nhật vì dữ liệu đang được thu thập",
                        Data = request
                    };
                }
                if (objectToUpdate == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Không tìm thấy đối tượng để cập nhật",
                        Data = request
                    };
                }

                string? originId = objectToUpdate.OriginId;
                if (request.ObjectPlatform == Platform.Facebook && request.Url != objectToUpdate.Url)
                {
                    try
                    {
                        var facebookToken = await FacebookHelper.GetCurentActiveAccessTokenAsync(_unitOfWork);
                        if (facebookToken == null)
                            throw new InvalidOperationException("Chưa có Facebook access token đang hoạt động.");

                        if (string.IsNullOrEmpty(facebookToken.AccessToken))
                            throw new InvalidOperationException("AccessToken hiện tại không hợp lệ hoặc rỗng.");

                        var response = await TryFacebookApiCall(request, facebookToken);

                        if (response.StatusCode == "403")
                        {
                            var newToken = await FacebookHelper.GetNewActiveAccessTokenAsync(_unitOfWork, facebookToken);
                            if (newToken == null)
                            {
                                return new ResponseViewModel
                                {
                                    StatusCode = "403",
                                    Message = "Không có token mới để thử lại. Tài khoản bị chặn hoặc yêu cầu xác minh checkpoint.",
                                    Data = request
                                };
                            }

                            response = await TryFacebookApiCall(request, newToken);
                        }

                        if (response.StatusCode != "200")
                        {
                            return response;
                        }

                        originId = response.Data?.ToString();

                        var checkObjectExistByOriginId = await CheckObjectExistByOriginIdExceptId(originId, request.ObjectPlatform, request.Id);
                        if (checkObjectExistByOriginId)
                        {
                            return new ResponseViewModel
                            {
                                StatusCode = "422",
                                Message = "OriginId này đã được sử dụng cho một đối tượng khác",
                                Data = request
                            };
                        }
                    }
                    catch (FormatException ex)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "400",
                            Message = "Lỗi định dạng dữ liệu đầu vào: " + ex.Message,
                            Data = request
                        };
                    }
                    catch (InvalidOperationException ex)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "500",
                            Message = $"Lỗi khi xử lý token Facebook: {ex.Message}",
                            Data = request
                        };
                    }
                }

                objectToUpdate.Name = request.Name;
                objectToUpdate.Url = request.Url;
                objectToUpdate.ObjectPlatform = request.ObjectPlatform;
                objectToUpdate.Type = request.Type;
                objectToUpdate.IsActive = request.IsActive;
                objectToUpdate.CreatedDate = request.CreatedDate;
                objectToUpdate.OriginId = originId;
                objectToUpdate.SecObjectId= request.SecObjectId;

                _unitOfWork.Object.Update(objectToUpdate);
                var result = await _unitOfWork.CommitAsync();

                return new ResponseViewModel
                {
                    StatusCode = result > 0 ? "200" : "400",
                    Message = result > 0 ? "Cập nhật thành công" : "Cập nhật thất bại",
                    Data = request
                };
            }
            catch (Exception ex)
            {
                // Gợi ý log lỗi tại đây nếu có ILogger
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Đã xảy ra lỗi hệ thống: " + ex.Message,
                    Data = request
                };
            }
        }

        private async Task<ResponseViewModel> TryFacebookApiCall(UpdateObjectCommand request, FacebookAccessTokens facebookToken)
        {
            try
            {
                string apiUrl = LinkHelper.GetFacebookGraphApiToGetFacebookIdLink(request.Url, facebookToken.AccessToken);
                var httpRequest = new HttpRequestMessage(HttpMethod.Get, apiUrl);
                var responseData = await _httpClient.SendAsync(httpRequest);
                var content = await responseData.Content.ReadAsStringAsync();

                if (responseData.IsSuccessStatusCode)
                {
                    var jObject = JObject.Parse(content);
                    var originId = jObject["id"]?.ToString();
                    if (string.IsNullOrEmpty(originId))
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "400",
                            Message = "Không lấy được ID từ Facebook API",
                            Data = request
                        };
                    }
                    return new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Lấy ID thành công",
                        Data = originId
                    };
                }

                var errorResponse = JObject.Parse(content);
                var errorCode = errorResponse["error"]?["code"]?.ToString();
                var errorSubCode = errorResponse["error"]?["error_subcode"]?.ToString();

                if (errorCode == "190" && errorSubCode == "490")
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "403",
                        Message = "Tài khoản bị chặn hoặc yêu cầu xác minh checkpoint",
                        Data = request
                    };
                }

                return new ResponseViewModel
                {
                    StatusCode = "400",
                    Message = "Đường dẫn không hợp lệ hoặc không tồn tại",
                    Data = request
                };
            }
            catch (Exception)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Lỗi khi gọi Facebook API hoặc phân tích phản hồi",
                    Data = request
                };
            }
        }

        private async Task<bool> CheckObjectExistByOriginIdExceptId(string? originId, Platform platform, Guid id)
        {
            if (string.IsNullOrEmpty(originId))
                return false;

            return await _unitOfWork.Object
                .FindAll(x => x.OriginId == originId && x.ObjectPlatform == platform && x.Id != id && x.CreatedBy == Guid.Parse(GetCurrentUserId()))
                .AnyAsync();
        }
    }
}