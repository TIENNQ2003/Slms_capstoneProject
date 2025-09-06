using Microsoft.Extensions.Options;
using SLMS.Crawl.ViewModel.CrawlerYoutube;
using SLMS.Crawl.ViewModel.CrawlerYoutube.Video;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Entity.EntityModel;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Web;
using Training.Data.Infrastructure.Interfaces;
using StackExchange.Redis;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Encryption;
using Microsoft.EntityFrameworkCore;
using SLMS.Crawler.Helper.RequestYoutube;
using SLMS.Crawler.Helper.Notification;
using SLMS.Crawler.Helper.CrawlingStatus;

namespace SLMS.Crawler.Handler.CrawlerYoutube
{
    public class CrawlerYoutubeBaseHandler : BaseHandler
    {
        protected readonly YoutubeApiSettings _youtubeApiSettings;
        protected readonly GeminiApiSettings _geminiApiSettings;
        protected readonly ApiKeyApiSettings _apiKeyApiSettings;
        protected readonly HttpClient _httpClient;
        protected readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        private readonly IServiceProvider _serviceProvider;
        protected readonly IDatabase _redis;
        private readonly ILogger<CrawlerYoutubeBaseHandler> _logger;
        private readonly CalculateRequestYoutube _calculateRequestYoutube;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;
        private readonly SendNotification _sendNotification;
        private readonly IServiceScopeFactory _scopeFactory;
        public CrawlerYoutubeBaseHandler(
           IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           HttpClient httpClient,
           IOptions<YoutubeApiSettings> youtubeApiSettings,
           IOptions<ApiKeyApiSettings> apiKeyApiSettings,
           IOptions<GeminiApiSettings> geminiApiSettings,
           IEventBusProducerService kafkaProducerService,
           IOptions<KafkaSettingsViewModel> kafkaOptions,
           IServiceProvider serviceProvider,
           IConnectionMultiplexer redis,
           ILogger<CrawlerYoutubeBaseHandler> logger,
           CalculateRequestYoutube calculateRequestYoutube,
           CrawlingStatusHelper crawlingStatusHelper,
           SendNotification sendNotification,
           IServiceScopeFactory scopeFactory
      ) : base(unitOfWork, httpContext)
        {
            _httpClient = httpClient;
            _youtubeApiSettings = youtubeApiSettings.Value;
            _geminiApiSettings = geminiApiSettings.Value;
            _apiKeyApiSettings = apiKeyApiSettings.Value;
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
            _serviceProvider = serviceProvider;
            _redis = redis.GetDatabase();
            _logger = logger;
            _calculateRequestYoutube = calculateRequestYoutube;
            _crawlingStatusHelper = crawlingStatusHelper;
            _sendNotification = sendNotification;
            _scopeFactory = scopeFactory;
        }
        public CrawlerYoutubeBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, HttpClient httpClient, IOptions<YoutubeApiSettings> youtubeApiSettings, IOptions<GeminiApiSettings> geminiApiSettings, IConnectionMultiplexer redis) : base(unitOfWork, httpContext)
        {
            _httpClient = httpClient;
            _youtubeApiSettings = youtubeApiSettings.Value;
            _geminiApiSettings = geminiApiSettings.Value;
            _redis = redis.GetDatabase();
        }
        protected string Key => _apiKeyApiSettings.Key;
        protected string IV => _apiKeyApiSettings.IV;
        protected string YoutubeBaseUrl => _youtubeApiSettings.BaseUrl;
        protected string BaseUrl => _geminiApiSettings.BaseUrl;
        protected string ModelName => _geminiApiSettings.ModelName;
        public async Task<bool> ShouldStopCrawlingAsync(Guid topicId)
        {
            string redisRunKey = $"run_topic_{topicId}";
            var redisValue = await _redis.StringGetAsync(redisRunKey);
            if (!redisValue.HasValue)
            {
                _logger.LogInformation("Topic {TopicId} đã được dừng, bỏ qua crawling", topicId);
                return true;
            }

            var topic = await _unitOfWork.Topic.GetById(topicId);
            if (topic?.Status == StatusCrawling.Completed)
            {
                _logger.LogInformation("Topic {TopicId} đã hoàn thành, bỏ qua crawling", topicId);
                return true;
            }

            return false;
        }

        public async Task<ApiKeys?> GetAvailableGeminiApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
               .Where(x => x.Note == "Gemini" && x.Status != ApikeyStatus.Exceeded)
               .FirstOrDefaultAsync();
            return availableKey;
        }

        public async Task<SLMS.Entity.EntityModel.ApiKeys?> GetAvailableYoutubeApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Status != ApikeyStatus.Exceeded
                    && x.Note.Equals("Youtube scraper")
                    && (x.ExpiresAt == null || x.ExpiresAt > DateTime.Now))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                if (availableKey != null)
                {
                    return availableKey;
                }
            }
            return null;
        }

        protected string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (var c in normalized)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            var noDiacritics = sb.ToString().Normalize(NormalizationForm.FormC);

            var simplified = Regex.Replace(noDiacritics, @"[^a-zA-Z0-9]", "").ToLowerInvariant();

            return simplified;
        }

        public async Task<Posts> InsertOrUpdatePost(
            Guid userId,
            VideoYoutubeViewModel video,
            Guid topicId,
            Objects? obj)
        {
            var existingPost = _unitOfWork.Post
                .FindAll(x => x.OriginPostId == video.VideoId && x.TopicId == topicId)
                .FirstOrDefault();

            if (existingPost != null)
            {
                // Update stats
                existingPost.ViewCount = video.ViewCount;
                existingPost.ReactionCount = video.ReactionCount;
                existingPost.CommentCount = video.CommentCount;
                existingPost.AuthorImageUrl = video.AuthorImageUrl;

                _unitOfWork.Post.Update(existingPost);
                await _unitOfWork.CommitAsync();

                return existingPost;
            }

            var newPost = new Posts
            {
                Id = Guid.NewGuid(),
                OriginPostId = video.VideoId,
                Title = video.Title,
                OriginUrl = video.Link,
                PublishDate = video.PublishedAt,
                TopicId = topicId,
                ObjectId = obj?.Id,
                ViewCount = video.ViewCount,
                ReactionCount = video.ReactionCount,
                CommentCount = video.CommentCount,
                AuthorImageUrl = video.AuthorImageUrl,
                PostPlatform = Platform.Youtube,
                IsActive = true,
                Content = "",
                SummaryContent = "",
                ReactionDetail = "",
                SentimentType = Sentiment.Neutral,
                MediaEffectType = MediaEffect.Neutral,
                MediaEffectSummary = ""
            };

            _unitOfWork.Post.Insert(newPost);
            await _unitOfWork.CommitAsync();

            return newPost;
        }


        public async Task<Posts> InsertOrUpdatePostNoObject(
            Guid userId,
            VideoYoutubeViewModel video,
            Guid topicId)
        {
            var originPostId = video.VideoId;

            // Kiểm tra bài post đã tồn tại chưa
            var existingPost = _unitOfWork.Post
                .FindAll(p => p.OriginPostId == originPostId && p.TopicId == topicId)
                .FirstOrDefault();

            if (existingPost != null)
            {
                // Update thông tin mới nhất
                existingPost.ViewCount = video.ViewCount;
                existingPost.ReactionCount = video.ReactionCount;
                existingPost.CommentCount = video.CommentCount;
                existingPost.AuthorImageUrl = video.AuthorImageUrl;

                _unitOfWork.Post.Update(existingPost);
                await _unitOfWork.CommitAsync();

                return existingPost;
            }

            var newPost = new Posts
            {
                Id = Guid.NewGuid(),
                OriginPostId = originPostId,
                Title = video.Title,
                TopicId = topicId,
                OriginUrl = video.Link,
                PostPlatform = Platform.Youtube,
                PublishDate = video.PublishedAt,
                ViewCount = video.ViewCount,
                ReactionCount = video.ReactionCount,
                CommentCount = video.CommentCount,
                ReshareCount = 0,
                SentimentType = Sentiment.Neutral,
                MediaEffectType = MediaEffect.Neutral,
                ReactionDetail = "",
                SummaryContent = "",
                Content = "",
                AuthorImageUrl = video.AuthorImageUrl,
                IsActive = true
            };

            _unitOfWork.Post.Insert(newPost);
            await _unitOfWork.CommitAsync();

            return newPost;
        }




        protected async Task<string?> GetChannelIdFromCustomUrlAsync(string apiKey, Guid topicId, string youtubeUrl)
        {
            if (string.IsNullOrWhiteSpace(youtubeUrl))
                return null;

            if (!youtubeUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                youtubeUrl = "https://" + youtubeUrl;

            var uri = new UriBuilder(youtubeUrl).Uri;
            var segments = uri.Segments;
            var customSegmentEncoded = segments.LastOrDefault()?.Trim('/');
            var customSegment = Uri.UnescapeDataString(customSegmentEncoded ?? string.Empty);

            var url = $"https://www.googleapis.com/youtube/v3/search" +
                      $"?part=snippet" +
                      $"&q={Uri.EscapeDataString(customSegment)}" +
                      $"&type=channel" +
                      $"&maxResults=5" +
                      $"&key={apiKey}";

            var responseMessage = await _httpClient.GetAsync(url);
            if (responseMessage.StatusCode == System.Net.HttpStatusCode.Forbidden || responseMessage.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                return "Exceeded";
            }
            if (!responseMessage.IsSuccessStatusCode)
            {
                return null;
            }
            await _calculateRequestYoutube.IncreaseTopicRequest(topicId, 100);
            var json = JsonDocument.Parse(await responseMessage.Content.ReadAsStringAsync());
            var items = json.RootElement.GetProperty("items").EnumerateArray();

            foreach (var item in items)
            {
                var snippet = item.GetProperty("snippet");
                var channelTitle = snippet.GetProperty("title").GetString();
                var channelId = item.GetProperty("snippet").GetProperty("channelId").GetString();

                if (string.Equals(channelTitle, customSegment, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(channelTitle.Replace(" ", ""), customSegment, StringComparison.OrdinalIgnoreCase))
                {
                    return channelId;
                }
            }

            var first = items.FirstOrDefault();
            if (first.ValueKind != JsonValueKind.Undefined)
            {
                return first.GetProperty("snippet").GetProperty("channelId").GetString();
            }

            return null;
        }

        protected async Task<string?> GetChannelIdFromHandleAsync(string apiKey, Guid topicId, string handle)
        {
            if (string.IsNullOrWhiteSpace(handle))
                return null;
            handle = handle.Trim();
            if (handle.StartsWith("https://www.youtube.com/@"))
            {
                handle = handle.Substring("https://www.youtube.com/@".Length);
            }

            else if (handle.StartsWith("https://youtube.com/@"))
            {
                handle = handle.Substring("https://youtube.com/@".Length);
            }

            else if (handle.StartsWith("http://youtube.com/@"))
            {
                handle = handle.Substring("http://youtube.com/@".Length);
            }

            else if (handle.StartsWith("http://www.youtube.com/@"))
            {
                handle = handle.Substring("http://www.youtube.com/@".Length);
            }

            else if (handle.StartsWith("@"))
                handle = handle.Substring(1);

            var url = $"https://www.googleapis.com/youtube/v3/channels" +
            $"?part=id" +
                      $"&forHandle={Uri.EscapeDataString("@" + handle)}" +
                      $"&key={apiKey}";

            var responseMessage = await _httpClient.GetAsync(url);
            if (responseMessage.StatusCode == System.Net.HttpStatusCode.Forbidden || responseMessage.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                return "Exceeded";
            }
            if (!responseMessage.IsSuccessStatusCode)
            {
                var errorContent = await responseMessage.Content.ReadAsStringAsync();
                Console.WriteLine($"[YouTube API ERROR] Status: {responseMessage.StatusCode}, Body: {errorContent}");
                return null;
            }
            await _calculateRequestYoutube.IncreaseTopicRequest(topicId, 1);
            var response = await responseMessage.Content.ReadAsStringAsync();

            var json = JsonDocument.Parse(response);
            var items = json.RootElement.GetProperty("items");

            if (items.GetArrayLength() == 0)
                return null;

            var channelId = items
                .EnumerateArray()
                .FirstOrDefault()
                .GetProperty("id")
                .GetString();

            return channelId;
        }
        protected async Task<string> extractChannelId(string apiKey, Guid topicId, string channelLink)
        {
            var result = "";
            if (channelLink.Contains("/c/"))
            {
                var check = await GetChannelIdFromCustomUrlAsync(apiKey, topicId, channelLink);
                if (check.Equals("Exceeded"))
                {
                    return "Exceeded";
                }
                else
                {
                    result = check;
                }
            }
            else if (channelLink.Contains("/@"))
            {
                var check = await GetChannelIdFromHandleAsync(apiKey, topicId, channelLink);
                if (check.Equals("Exceeded"))
                {
                    return "Exceeded";
                }
                else
                {
                    result = check;
                }
            }
            else if (channelLink.StartsWith("UC"))
            {
                result = channelLink;
            }
            return result;
        }
    }
}
