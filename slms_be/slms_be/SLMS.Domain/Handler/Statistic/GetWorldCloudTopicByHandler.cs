using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SLMS.Domain.Command.Statistics;
using SLMS.Domain.ViewModel;
using SLMS.Domain.ViewModel.Statistics;
using System.Text;
using System.Text.RegularExpressions;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Domain.Handler.Statistic
{
    public class GetWordCloudByTopicHandler : BaseHandler, IRequestHandler<GetWorldCloudTopicQuery, ResponseViewModel>
    {
        private readonly ILogger<GetWordCloudByTopicHandler> _logger;
        private static readonly HashSet<string> StopWords = new()
        {
            "và", "của", "là", "trong", "các", "một", "với", "được", "khi", "rằng", "thì",
            "này", "đã", "hay", "ở", "cho", "có", "như", "tôi", "em", "anh", "vì", "sẽ", "lúc"
            // thêm các từ bạn muốn lọc
        };

        public GetWordCloudByTopicHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, ILogger<GetWordCloudByTopicHandler> logger)
            : base(unitOfWork, httpContext)
        {
            _logger = logger;
        }

        public async Task<ResponseViewModel> Handle( GetWorldCloudTopicQuery request, CancellationToken cancellationToken)
        {
            try
            {

                Console.OutputEncoding = Encoding.UTF8;
                var userId = GetCurrentUserId();

                var topicQuery = _unitOfWork.Topic.GetQueryable()
                    .Where(t => t.IsActive && t.UserId.ToString() == userId);

                if (request.TopicId.HasValue)
                {
                    topicQuery = topicQuery.Where(t => t.Id == request.TopicId);
                }

                var topics = await topicQuery.ToListAsync(cancellationToken);
                var topicIds = topics.Select(t => t.Id).ToList();

                var postsQuery = _unitOfWork.Post.GetQueryable()
                    .Where(p => p.IsActive && topicIds.Contains(p.TopicId));

                if (request.FromDate.HasValue)
                {
                    postsQuery = postsQuery.Where(p => p.PublishDate >= request.FromDate.Value);
                }

                if (request.ToDate.HasValue)
                {
                    postsQuery = postsQuery.Where(p => p.PublishDate <= request.ToDate.Value);
                }

                var titles = await postsQuery.Select(p => p.Title).ToListAsync(cancellationToken);

                var wordList = new List<string>();
                foreach (var title in titles)
                {
                    var clean = CleanText(title);
                    var split = clean.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    wordList.AddRange(split.Where(w => w.Length > 2 && !StopWords.Contains(w)));
                }

                var grouped = wordList
                    .GroupBy(w => w.ToLower())
                    .Select(g => new WorldCloudItemViewModel
                    {
                        text = g.Key,
                        value = g.Count()
                    })
                    .OrderByDescending(w => w.value)
                    .Take(100)
                    .ToList();

                return Success(grouped, "Thành công");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Statistic] Word Cloud Handler Exception");
                return Error("Lỗi khi lấy dữ liệu word cloud");
            }
        }

        private string CleanText(string input)
        {
            var cleaned = input.ToLowerInvariant();
            // Giữ lại toàn bộ ký tự chữ cái Unicode và khoảng trắng
            cleaned = Regex.Replace(cleaned, @"[^\p{L}\s]", " ");
            cleaned = Regex.Replace(cleaned, @"\s+", " ").Trim();
            return cleaned;
        }
    }
}