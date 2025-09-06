using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SLMS.Crawl.ViewModel.CrawlerTiktok;
using SLMS.Crawl.ViewModel.CrawlerTiktok.Comment;
using SLMS.Crawl.ViewModel.GeminiPrompt;
using SLMS.Crawler.Command.GeminiPrompt;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Helper.Encryption;
using SLMS.Crawler.Helper.Notification;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Crawler.Handler.CrawlerTiktok
{
    public class CrawlerTiktokBaseHandler : BaseHandler
    {
        protected readonly TiktokApiSettings _tiktokApiSettings;
        protected readonly HttpClient _httpClient;
        protected readonly GeminiApiSettings _geminiApiSettings;
        protected readonly IDatabase _redis;
        protected readonly ApiKeyApiSettings _apiKeyApiSettings;
        private readonly ILogger<CrawlerTiktokBaseHandler> _logger;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;
        private readonly SendNotification _sendNotification;

        //public CrawlerTiktokBaseHandler(
        //    IUnitOfWork unitOfWork,
        //    HttpClient httpClient,
        //    IOptions<TiktokApiSettings> tiktokApiSettings,
        //    IOptions<GeminiApiSettings> geminiApiSettings,
        //    IConnectionMultiplexer redis,
        //    ILogger<CrawlerTiktokBaseHandler> logger) : base(unitOfWork)
        //{
        //    _httpClient = httpClient;
        //    _tiktokApiSettings = tiktokApiSettings.Value;
        //    _geminiApiSettings = geminiApiSettings.Value;
        //    _redis = redis.GetDatabase();
        //    _logger = logger;
        //}
        public CrawlerTiktokBaseHandler(IUnitOfWork unitOfWork,
            HttpClient httpClient,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            IOptions<TiktokApiSettings> tiktokApiSettings,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IConnectionMultiplexer redis,
            CrawlingStatusHelper crawlingStatusHelper,
            SendNotification sendNotification,
            ILogger<CrawlerTiktokBaseHandler> logger
            ) : base(unitOfWork)
        {
            _httpClient = httpClient;
            _apiKeyApiSettings = apiKeyApiSettings.Value;
            _tiktokApiSettings = tiktokApiSettings.Value;
            _geminiApiSettings = geminiApiSettings.Value;
            _redis = redis.GetDatabase();
            _crawlingStatusHelper = crawlingStatusHelper;
            _sendNotification = sendNotification;
            _logger = logger;
        }
        protected string Key => _apiKeyApiSettings.Key;
        protected string IV => _apiKeyApiSettings.IV;
        protected string RapidApiHost => _tiktokApiSettings.Host;
        protected string HostForSearch => _tiktokApiSettings.HostForSearch;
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
        protected async Task<string> getSecurityObjectId(string url)
        {
            var TiktokApiKey = await GetAvailableTiktokApiKeyAsync();
            var apikey = EncryptionHelper.Decrypt(TiktokApiKey.ApiKey, Key, IV);
            if (TiktokApiKey == null)
            {
                return null;
            }
            var userName = ExtractUsername(url);
            if (string.IsNullOrEmpty(userName)) return null;

            var encodedUsername = Uri.EscapeDataString(userName);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            string apiUrlBase = $"https://tiktok-api23.p.rapidapi.com/api/user/info?uniqueId={encodedUsername}";
            var httpRequest = new HttpRequestMessage(HttpMethod.Get, apiUrlBase);
            httpRequest.Headers.Add("x-rapidapi-host", HostForSearch);
            httpRequest.Headers.Add("x-rapidapi-key", apikey);

            var response = await _httpClient.SendAsync(httpRequest);
            TiktokApiKey.QuotaUsed = TiktokApiKey.QuotaUsed + 1;
            _unitOfWork.ApiKey.Update(TiktokApiKey);
            await _unitOfWork.CommitAsync();
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return response.StatusCode.ToString();
        }
        public async Task<SLMS.Entity.EntityModel.ApiKeys?> GetAvailableGeminiApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Note.Equals("Gemini") && x.Status != ApikeyStatus.Exceeded)
                .FirstOrDefaultAsync();
            return availableKey;
        }

        public async Task<SLMS.Entity.EntityModel.ApiKeys?> GetAvailableTiktokApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Status != ApikeyStatus.Exceeded
                    && x.Note.Equals("Tiktok scraper")
                    && (x.ExpiresAt == null || x.ExpiresAt > DateTime.Now))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                return availableKey;
            }
            return null;
        }

        protected string ExtractUsername(string url)
        {
            var match = Regex.Match(url, @"tiktok\.com/@([^/?]+)");
            return match.Success ? match.Groups[1].Value : null;
        }
        protected string ExtractAwemeId(string url)
        {
            var match = Regex.Match(url, @"video/(\d+)");
            return match.Success ? match.Groups[1].Value : null;
        }
    }
}
