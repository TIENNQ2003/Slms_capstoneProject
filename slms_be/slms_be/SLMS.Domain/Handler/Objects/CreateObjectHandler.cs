using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using SLMS.Domain.Command.Objects;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Helper.Facebook;
using SLMS.Domain.Helper.Url;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using SLMS.Entity.EntityModel;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Objects
{
    public class CreateObjectHandler : ObjectBaseHandler, IRequestHandler<CreateObjectCommand, ResponseViewModel>
    {
        //private readonly HttpClient _httpClient;

        public CreateObjectHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings, IOptions<TiktokApiSettings> tiktokApiSettings, HttpClient httpClient) : base(unitOfWork, httpContext, apiKeyApiSettings, tiktokApiSettings,httpClient)
        {
        }

        public async Task<ResponseViewModel> Handle(CreateObjectCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var checkObject = await CheckObjectExist(request.Name, request.Url, request.ObjectPlatform);
                if (checkObject)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "422",
                        Message = "Đối tượng này đã tồn tại",
                        Data = request
                    };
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
                if (request.ObjectPlatform == Platform.Tiktok)
                {
                    var securityObjectId= await getSecurityObjectId(request.Url);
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

                if (Platform.Facebook == request.ObjectPlatform)
                {
                    try
                    {
                        var facebookToken = await FacebookHelper.GetCurentActiveAccessTokenAsync(_unitOfWork);
                    if (facebookToken is null)
                        throw new InvalidOperationException("Chưa có Facebook access token đang hoạt động.");

                    if (string.IsNullOrEmpty(facebookToken.AccessToken))
                        throw new InvalidOperationException("AccessToken hiện tại không hợp lệ hoặc rỗng.");

                    var response = await TryFacebookApiCall(request, facebookToken);

                    if (response.StatusCode == "403")
                    {
                        var newToken = await FacebookHelper.GetNewActiveAccessTokenAsync(_unitOfWork, facebookToken);
                        if (newToken is null)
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

                    request.OriginId = response.Data?.ToString();

                    var checkObjectExistByOriginId = await CheckObjectExist(request.Name, request.OriginId, request.ObjectPlatform);
                    if (checkObjectExistByOriginId)
                    {
                        return new ResponseViewModel
                        {
                            StatusCode = "422",
                            Message = "Đối tượng với OriginId này đã tồn tại",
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

                var objectEntity = new SLMS.Entity.EntityModel.Objects
                {
                    Name = request.Name,
                    Url = request.Url,
                    UserId = Guid.Parse(GetCurrentUserId()),
                    ObjectPlatform = request.ObjectPlatform,
                    Type = request.Type,
                    OriginId = request.OriginId,
                    SecObjectId = request.SecObjectId,
                    IsActive = true
                };

                _unitOfWork.Object.Insert(objectEntity);
                var result = await _unitOfWork.CommitAsync();
                var responseViewModel = new ResponseViewModel();

                if (result > 0)
                {
                    responseViewModel = new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Thêm thành công",
                        Data = request
                    };
                }
                else
                {
                    responseViewModel = new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Thêm thất bại",
                        Data = request
                    };
                }

                return responseViewModel;
            }
            catch (Exception ex)
            {
                // Gợi ý: Log lỗi tại đây nếu bạn có hệ thống logging
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Đã xảy ra lỗi hệ thống: " + ex.Message,
                    Data = request
                };
            }
        }

        private async Task<ResponseViewModel> TryFacebookApiCall(CreateObjectCommand request, FacebookAccessTokens facebookToken)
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
    }
}