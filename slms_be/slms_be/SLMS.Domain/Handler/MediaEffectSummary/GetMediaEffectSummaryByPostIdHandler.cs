using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Domain.Command.MediaEffectSummary;
using SLMS.Domain.Service.Interface.Kafka;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Kafka;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.MediaEffectSummary
{
    public class GetMediaEffectSummaryByPostIdHandler : MediaEffectSummaryBaseHandler, IRequestHandler<GetMediaEffectSummaryByPostIdCommand, ResponseViewModel>
    {
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        public GetMediaEffectSummaryByPostIdHandler(IUnitOfWork unitOfWork, IOptions<KafkaSettingsViewModel> kafkaOptions, IEventBusProducerService kafkaProducerService) : base(unitOfWork)
        {
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
        }
        public async Task<ResponseViewModel> Handle(GetMediaEffectSummaryByPostIdCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var post = _unitOfWork.Post.GetQueryable().FirstOrDefault(x => x.Id == request.PostId);
                if (post == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Bài đăng không tồn tại",
                        Data = request
                    };
                }

                var sentimentList = _unitOfWork.Comment.GetQueryable()
                    .Where(x => x.PostId == request.PostId)
                    .Select(x => (int)x.CommentSentimentType)
                    .ToList();

                var cmd = new
                {
                    PostId = request.PostId,
                    Sentiments = sentimentList
                };

                string json = JsonConvert.SerializeObject(cmd);
                await _kafkaProducerService.PublishRoundRobinAsync(_kafka.GetMediaEffectSummary, json);

                return new ResponseViewModel
                {
                    StatusCode = "202",
                    Message = "Yêu cầu phân tích hiệu ứng truyền thông đã được gửi.",
                    Data = post.Id
                };

            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "500",
                    Message = "Có lỗi đã xảy ra khi phân tích hiệu ứng truyền thông",
                    Data = ex.Message,
                };
            }
        }
    }
}
