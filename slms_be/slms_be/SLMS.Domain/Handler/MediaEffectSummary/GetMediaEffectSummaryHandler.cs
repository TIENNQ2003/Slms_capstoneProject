using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Domain.Command.MediaEffectSummary;
using SLMS.Domain.Command.Posts;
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
    public class GetMediaEffectSummaryHandler : MediaEffectSummaryBaseHandler, IRequestHandler<GetMediaEffectSummaryByPostIdCommand, ResponseViewModel>
    {
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        public GetMediaEffectSummaryHandler(IUnitOfWork unitOfWork, IOptions<KafkaSettingsViewModel> kafkaOptions, IEventBusProducerService kafkaProducerService) : base(unitOfWork)
        {
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
        }
        public async Task<ResponseViewModel> Handle(GetMediaEffectSummaryByPostIdCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var post = await _unitOfWork.Post.GetById(request.PostId);
                if (post == null)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "404",
                        Message = "Bài đăng không tồn tại",
                        Data = request
                    };
                }

                var sentimentList = (_unitOfWork.Comment.GetQueryable().Where(x => x.PostId == request.PostId)
                    .Select(x => (int)x.CommentSentimentType)
                    .ToList());

                try
                {
                    var cmd = new MediaEffectPromptCommand
                    {
                        PostId = request.PostId,
                        Sentiments = sentimentList,
                    };
                    string json = JsonConvert.SerializeObject(cmd);
                    await _kafkaProducerService.PublishRoundRobinAsync(_kafka.GetMediaEffectSummary, json);

                    return new ResponseViewModel
                    {
                        StatusCode = "200",
                        Message = "Đang lấy hiệu ứng truyền thông cho postId: " + post.Id,
                        Data = post.Id
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseViewModel
                    {
                        StatusCode = "500",
                        Message = $"Exception while producing: {ex.Message}",
                        Data = ex
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseViewModel
                {
                    StatusCode = "404",
                    Message = "Bài đăng không tồn tại",
                    Data = request
                };
            }
        }
    }
}
