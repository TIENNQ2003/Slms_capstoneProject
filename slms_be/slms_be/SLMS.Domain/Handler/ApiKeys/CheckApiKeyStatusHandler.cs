using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Domain.Command.ApiKeys;
using SLMS.Domain.Helper.ApiKey;
using SLMS.Domain.Service.Interface.Kafka;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.ApiKeys
{
    public class CheckApiKeyStatusHandler : ApiKeyBaseHandler, IRequestHandler<CheckApiKeyStatusCommand, ResponseViewModel>
    {
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;

        public CheckApiKeyStatusHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IEventBusProducerService kafkaProducerService
            ) : base(unitOfWork, httpContext, apiKeyApiSettings)
        {
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
        }

        public async Task<ResponseViewModel> Handle(CheckApiKeyStatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var requestId = Guid.NewGuid().ToString();

                var kafkaMessage = new
                {
                    Id = request.Id,
                    RequestId = requestId,
                    UserId = GetCurrentUserId()
                };

                await _kafkaProducerService.PublishRoundRobinAsync(
                    _kafka.CheckApiKeyStatus,
                    JsonConvert.SerializeObject(kafkaMessage));

                return new ResponseViewModel
                {
                    StatusCode = "202",
                    Message = "Yêu cầu kiểm tra API đang được xử lý...",
                    Data = new { RequestId = requestId }
                };
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Đã xảy ra lỗi khi gửi yêu cầu kiểm tra API.",
                    Data = ex.Message
                };
            }
        }
    }
}
