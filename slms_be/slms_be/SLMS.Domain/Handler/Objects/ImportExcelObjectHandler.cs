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
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Objects
{
    public class ImportExcelObjectHandler : ObjectBaseHandler, IRequestHandler<ImportExcelObjectCommand, ResponseViewModel>
    {
        //private readonly HttpClient _httpClient;

        public ImportExcelObjectHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings, IOptions<TiktokApiSettings> tiktokApiSettings, HttpClient httpClient) : base(unitOfWork, httpContext, apiKeyApiSettings, tiktokApiSettings, httpClient)
        {
        }

        public async Task<ResponseViewModel> Handle(ImportExcelObjectCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if(request.CreateObjects.Count == 0)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "400",
                        Message = "Danh sách trống",
                        Data = request
                    };
                }
                foreach (var item in request.CreateObjects)
                {
                    var checkObject = await CheckObjectExist(item.Name, item.Url, item.ObjectPlatform);
                    if (checkObject)
                    {
                        continue;
                    }

                    var isValidateObject = await CheckValidateUrl(item.Url, item.ObjectPlatform);
                    if (!isValidateObject)
                    {
                        continue;
                    }
                    if (item.ObjectPlatform == Platform.Tiktok)
                    {
                        var securityObjectId = await getSecurityObjectId(item.Url);
                        if (securityObjectId == null)
                        {
                            continue;
                        }
                        item.SecObjectId = securityObjectId;
                    }

                    if (Platform.Facebook == item.ObjectPlatform)
                    {
                        try
                        {
                            var facebookToken = await FacebookHelper.GetCurentActiveAccessTokenAsync(_unitOfWork);
                            if (facebookToken is null)
                                throw new InvalidOperationException("Chưa có Facebook access token đang hoạt động.");

                            if (string.IsNullOrEmpty(facebookToken.AccessToken))
                                throw new InvalidOperationException("AccessToken hiện tại không hợp lệ hoặc rỗng.");

                            var response = await TryFacebookApiCall(item, facebookToken);

                            if (response.StatusCode == "403")
                            {
                                var newToken = await FacebookHelper.GetNewActiveAccessTokenAsync(_unitOfWork, facebookToken);
                                if (newToken is null)
                                {
                                    continue;
                                }

                                response = await TryFacebookApiCall(item, newToken);
                            }

                            if (response.StatusCode != "200")
                            {
                                continue;
                            }

                            item.OriginId = response.Data?.ToString();

                            var checkObjectExistByOriginId = await CheckObjectExist(item.Name, item.OriginId, item.ObjectPlatform);
                            if (checkObjectExistByOriginId)
                            {
                                continue;
                            }
                        }
                        catch (FormatException ex)
                        {
                            continue;
                        }
                        catch (InvalidOperationException ex)
                        {
                            continue;
                        }
                    }

                    var objectEntity = new SLMS.Entity.EntityModel.Objects
                    {
                        Name = item.Name,
                        Url = item.Url,
                        UserId = Guid.Parse(GetCurrentUserId()),
                        ObjectPlatform = item.ObjectPlatform,
                        Type = item.Type,
                        OriginId = item.OriginId,
                        SecObjectId = item.SecObjectId,
                        IsActive = true
                    };

                    _unitOfWork.Object.Insert(objectEntity);
                    await _unitOfWork.CommitAsync();
                }

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = "Thêm thành công",
                    Data = request
                };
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