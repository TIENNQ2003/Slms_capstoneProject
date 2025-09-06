using MediatR;
using Microsoft.Extensions.Options;
using SLMS.AI.Command.ApiKeys;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Encryption;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.ViewModel;
using SLMS.Entity.EntityModel;
using System.Net;
using System.Text;
using System.Text.Json;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Handler.ApiKey
{
    public class CheckApikeyStatusHandler : ApiKeybaseHandler, IRequestHandler<CheckApiKeyStatusCommand, ResponseViewModel>
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CheckApikeyStatusHandler(IUnitOfWork unitOfWork,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            TokenGeminiHelper tokenGeminiHelper,
            IHttpClientFactory httpClientFactory) :
            base(unitOfWork, geminiApiSettings, apiKeyApiSettings, tokenGeminiHelper, httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ResponseViewModel> Handle(CheckApiKeyStatusCommand request, CancellationToken cancellationToken)
        {
            var apiEntity = await _unitOfWork.ApiKey.GetById(request.Id);
            if (apiEntity == null)
                return new ResponseViewModel
                {
                    StatusCode = "404",
                    Message = "Không tìm thấy api."
                };

            try
            {
                ApikeyStatus newStatus = ApikeyStatus.Warning;

                switch (apiEntity.Platform?.ToLower())
                {
                    case "googleai":
                        newStatus = await CheckGeminiApiStatusAsync(apiEntity, cancellationToken);
                        break;

                    case "youtube":
                        newStatus = await CheckYoutubeApiStatusAsync(apiEntity, cancellationToken);
                        break;

                    case "apify":
                        newStatus = await CheckApifyApiStatusAsync(apiEntity, cancellationToken);
                        break;

                    case "tiktok":
                        newStatus = await CheckTiktokApiStatusAsync(apiEntity, cancellationToken);
                        break;

                    case "google":
                        newStatus = await CheckGoogleNewsApiStatusAsync(apiEntity, cancellationToken);
                        break;

                    case "facebook":
                        newStatus = await CheckFacebookApiStatusAsync(apiEntity, cancellationToken);
                        break;

                    default:
                        return new ResponseViewModel
                        {
                            StatusCode = "400",
                            Message = $"Platform '{apiEntity.Platform}' không được hỗ trợ."
                        };
                }

                // Update API status
                apiEntity.Status = newStatus;
                _unitOfWork.ApiKey.Update(apiEntity);
                await _unitOfWork.CommitAsync();

                return new ResponseViewModel
                {
                    StatusCode = "200",
                    Message = $"Trạng thái API đã được cập nhật: {GetStatusMessage(newStatus)}"
                };
            }
            catch (Exception ex)
            {
                // Log exception here if you have logging
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = $"Lỗi khi kiểm tra API: {ex.Message}"
                };
            }
        }

        private async Task<ApikeyStatus> CheckGeminiApiStatusAsync(ApiKeys apiEntity, CancellationToken cancellationToken)
        {
            try
            {
                var (res, hasError) = await SendPromptToGeminiAsync("This is health check request. Response status code only");
                Console.WriteLine("[RESPONSE]: " + res);
                return hasError ? ApikeyStatus.Exceeded : ApikeyStatus.OK;
            }
            catch
            {
                return ApikeyStatus.Warning;
            }
        }
        /// <summary>
        /// Tested: OK
        /// </summary>
        /// <param name="apiEntity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task<ApikeyStatus> CheckYoutubeApiStatusAsync(ApiKeys apiEntity, CancellationToken cancellationToken)
        {
            try
            {
                var apiKeyDecrypt = EncryptionHelper.Decrypt(apiEntity.ApiKey, Key, IV);
                var testUrl = $"https://youtube.googleapis.com/youtube/v3/videos?part=id&id=dQw4w9WgXcQ&key={apiKeyDecrypt}";

                using var httpClient = _httpClientFactory.CreateClient();
                var response = await httpClient.GetAsync(testUrl, cancellationToken);
                if(response.StatusCode == HttpStatusCode.OK)
                {
                    apiEntity.QuotaUsed += 1;
                    _unitOfWork.ApiKey.Update(apiEntity);
                    await _unitOfWork.CommitAsync();
                }
                return MapStatusCodeToApiKeyStatus(response.StatusCode);
            }
            catch
            {
                return ApikeyStatus.Warning;
            }
        }
        /// <summary>
        /// Tested: OK
        /// </summary>
        /// <param name="apiEntity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task<ApikeyStatus> CheckTiktokApiStatusAsync(ApiKeys apiEntity, CancellationToken cancellationToken)
        {
            try
            {
                var apiKeyDecrypt = EncryptionHelper.Decrypt(apiEntity.ApiKey, Key, IV);
                var testUrl = "https://tiktok-api23.p.rapidapi.com/api/user/info?uniqueId=taylorswift";
                using var httpClient = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Get, testUrl);
                request.Headers.Add("x-rapidapi-host", "tiktok-api23.p.rapidapi.com");
                request.Headers.Add("x-rapidapi-key", apiKeyDecrypt);

                var response = await httpClient.SendAsync(request, cancellationToken);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    apiEntity.QuotaUsed += 1;
                    _unitOfWork.ApiKey.Update(apiEntity);
                    await _unitOfWork.CommitAsync();
                }
                return MapStatusCodeToApiKeyStatus(response.StatusCode);
            }
            catch
            {
                return ApikeyStatus.Warning;
            }
        }

        private async Task<ApikeyStatus> CheckFacebookApiStatusAsync(ApiKeys apiEntity, CancellationToken cancellationToken)
        {
            try
            {
                var apiKeyDecrypt = EncryptionHelper.Decrypt(apiEntity.ApiKey, Key, IV);
                var testUrl = "https://facebook-scraper3.p.rapidapi.com/search/videos?query=facebook";
                using var httpClient = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Get, testUrl);
                request.Headers.Add("x-rapidapi-host", "facebook-scraper3.p.rapidapi.com");
                request.Headers.Add("x-rapidapi-key", apiKeyDecrypt);

                var response = await httpClient.SendAsync(request, cancellationToken);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    apiEntity.QuotaUsed += 1;
                    _unitOfWork.ApiKey.Update(apiEntity);
                    await _unitOfWork.CommitAsync();
                }
                return MapStatusCodeToApiKeyStatus(response.StatusCode);
            }
            catch
            {
                return ApikeyStatus.Warning;
            }
        }

        /// <summary>
        /// Tested: OK
        /// </summary>
        /// <param name="apiEntity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task<ApikeyStatus> CheckApifyApiStatusAsync(ApiKeys apiEntity, CancellationToken cancellationToken)
        {
            try
            {
                var apiKeyDecrypt = EncryptionHelper.Decrypt(apiEntity.ApiKey, Key, IV);
                var testUrl = $"https://api.apify.com/v2/actor-tasks?token={apiKeyDecrypt}&limit=1";

                using var httpClient = _httpClientFactory.CreateClient();
                var response = await httpClient.GetAsync(testUrl, cancellationToken);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    apiEntity.QuotaUsed += 1;
                    _unitOfWork.ApiKey.Update(apiEntity);
                    await _unitOfWork.CommitAsync();
                }
                return MapStatusCodeToApiKeyStatus(response.StatusCode);
            }
            catch
            {
                return ApikeyStatus.Warning;
            }
        }

        /// <summary>
        /// Tested: OK
        /// </summary>
        /// <param name="apiEntity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task<ApikeyStatus> CheckGoogleNewsApiStatusAsync(ApiKeys apiEntity, CancellationToken cancellationToken)
        {
            try
            {
                var apiKeyDecrypt = EncryptionHelper.Decrypt(apiEntity.ApiKey, Key, IV);
                var testUrl = "https://real-time-news-data.p.rapidapi.com/search?query=test&limit=1&country=VN&lang=vi";

                using var httpClient = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Get, testUrl);
                request.Headers.Add("x-rapidapi-host", "real-time-news-data.p.rapidapi.com");
                request.Headers.Add("x-rapidapi-key", apiKeyDecrypt);

                var response = await httpClient.SendAsync(request, cancellationToken);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    apiEntity.QuotaUsed += 1;
                    _unitOfWork.ApiKey.Update(apiEntity);
                    await _unitOfWork.CommitAsync();
                }

                return MapStatusCodeToApiKeyStatus(response.StatusCode);
            }
            catch
            {
                return ApikeyStatus.Warning;
            }
        }

        private static ApikeyStatus MapStatusCodeToApiKeyStatus(HttpStatusCode statusCode)
        {
            return statusCode switch
            {
                HttpStatusCode.OK => ApikeyStatus.OK,
                HttpStatusCode.TooManyRequests => ApikeyStatus.Exceeded,
                HttpStatusCode.Forbidden => ApikeyStatus.Exceeded,
                HttpStatusCode.Unauthorized => ApikeyStatus.Exceeded,
                HttpStatusCode.PaymentRequired => ApikeyStatus.Exceeded,
                _ => ApikeyStatus.Warning
            };
        }

        private static string GetStatusMessage(ApikeyStatus status)
        {
            return status switch
            {
                ApikeyStatus.OK => "Hoạt động bình thường",
                ApikeyStatus.Exceeded => "Đã vượt quá giới hạn",
                ApikeyStatus.Warning => "Cảnh báo - Có vấn đề",
                _ => "Không xác định"
            };
        }
    }
}