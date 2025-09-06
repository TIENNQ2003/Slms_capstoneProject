using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using SLMS.Domain.Command.TopicDataUsages;
using SLMS.Domain.Helper.SlmsSpring;
using SLMS.Domain.ViewModel;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.TopicDataUsages
{
    public class UpdateTopicDataUsageHandler : TopicDataUsageBaseHandler, IRequestHandler<UpdateTopicDataUsageCommand, ResponseViewModel>
    {
        private readonly HttpClient _httpClient;
        private readonly string? _baseUrl;

        public UpdateTopicDataUsageHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IHttpClientFactory httpClientFactory,
            IOptions<SlmsSpring> slmsSpringOptions)
            : base(unitOfWork, httpContextAccessor)
        {
            _httpClient = httpClientFactory.CreateClient();
            _baseUrl = slmsSpringOptions.Value.BaseUrl?.TrimEnd('/');
        }

        public async Task<ResponseViewModel> Handle(UpdateTopicDataUsageCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(_baseUrl))
            {
                return new ResponseViewModel
                {
                    StatusCode = ((int)HttpStatusCode.BadRequest).ToString(),
                    Message = "Chưa cấu hình đường dẫn SlmsSpring.BaseUrl"
                };
            }

            var url = $"{_baseUrl}/api/topic-data-usage/update-topic-data-usage";

            var bearer = _httpContext.HttpContext?.Request?.Headers["Authorization"].FirstOrDefault();
            if (!string.IsNullOrEmpty(bearer))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", bearer.Split(' ').Last());
            }

            try
            {
                var httpResponse = await _httpClient.PostAsJsonAsync(url, new { topicIds = request.TopicIds }, cancellationToken);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = ((int)httpResponse.StatusCode).ToString(),
                        Message = $"Lỗi HTTP {(int)httpResponse.StatusCode} - {httpResponse.ReasonPhrase}"
                    };
                }

                var result = await httpResponse.Content.ReadFromJsonAsync<ResponseViewModel>(cancellationToken: cancellationToken);

                if (result == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = ((int)HttpStatusCode.BadRequest).ToString(),
                        Message = "Phản hồi từ máy chủ rỗng",
                        Data = null
                    };
                }

                result.StatusCode = ((int)HttpStatusCode.OK).ToString();
                result.Message ??= "Cập nhật dữ liệu chủ đề thành công";
                return result;
            }
            catch (HttpRequestException ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = ((int)HttpStatusCode.BadRequest).ToString(),
                    Message = $"Gọi API thất bại: {ex.Message}",
                    Data = null
                };
            }
            catch (TaskCanceledException)
            {
                return new ResponseViewModel
                {
                    StatusCode = ((int)HttpStatusCode.RequestTimeout).ToString(),
                    Message = "Yêu cầu đến API bị quá thời gian chờ (timeout)",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = ((int)HttpStatusCode.InternalServerError).ToString(),
                    Message = $"Lỗi không xác định: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}
