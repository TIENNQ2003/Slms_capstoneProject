using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Encryption;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Handler.Gemini.GeminiGoogle
{
    public class GetSentimentGoogleBaseHandler : BaseHandler
    {
        protected readonly GeminiApiSettings _geminiApiSettings;
        protected readonly ApiKeyApiSettings _apiKeyApiSettings;
        private readonly ILogger<GetSentimentGoogleBaseHandler> _logger;
        protected readonly HttpClient _httpClient;
        private readonly SendNotification _sendNotification;
        private readonly TokenGeminiHelper _tokenGeminiHelper;

        public GetSentimentGoogleBaseHandler(
            IUnitOfWork unitOfWork,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            HttpClient httpClient,
            SendNotification sendNotification,
            TokenGeminiHelper tokenGeminiHelper,
            ILogger<GetSentimentGoogleBaseHandler> logger)
            : base(unitOfWork)
        {
            _apiKeyApiSettings = apiKeyApiSettings.Value;
            _geminiApiSettings = geminiApiSettings.Value;
            _httpClient = httpClient;
            _sendNotification = sendNotification;
            _tokenGeminiHelper = tokenGeminiHelper;
            _logger = logger;
        }

        protected string Key => _apiKeyApiSettings.Key;
        protected string IV => _apiKeyApiSettings.IV;
        protected string BaseUrl => _geminiApiSettings.BaseUrl;
        protected string ModelName => _geminiApiSettings.ModelName;

        public async Task<ApiKeys?> GetAvailableGeminiApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
               .Where(x => x.Note == "Gemini" && x.Status != ApikeyStatus.Exceeded)
               .FirstOrDefaultAsync();

            return availableKey;
        }

        protected async Task<(string, bool)> SendPromptToGeminiAsync(string prompt, Guid topicId, Guid userId)
        {
            var availablekey = await GetAvailableGeminiApiKeyAsync();
            if (availablekey == null)
            {
                return new(string.Empty, true);
            }
            var geminiApiKeyDecrypt = EncryptionHelper.Decrypt(availablekey.ApiKey, Key, IV);
            if (availablekey == null)
            {
                return new(string.Empty, true);
            }
            var apiUrl = BaseUrl;
            var model = ModelName;
            if (availablekey.Status == ApikeyStatus.Exceeded)
            {
                return new(string.Empty, true);
            }
            var requestBody = new
            {
                contents = new[]
                {
            new
            {
                parts = new[]
                {
                    new { text = prompt }
                }
            }
        }
            };

            var json = System.Text.Json.JsonSerializer.Serialize(requestBody);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            var url = $"{apiUrl}models/{model}:generateContent?key={geminiApiKeyDecrypt}";

            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = httpContent
            };

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == HttpStatusCode.TooManyRequests || response.StatusCode == HttpStatusCode.Forbidden) // hoặc (int)response.StatusCode == 429
                {
                    return new(string.Empty, true);
                }
                else
                {
                    return new(string.Empty, false);
                }
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(responseContent);
            var root = document.RootElement;
            int totalTokensFromResponse = 0;
            if (root.TryGetProperty("usageMetadata", out var usageMetadataElement))
            {
                if (usageMetadataElement.TryGetProperty("totalTokenCount", out var totalTokenCountElement) &&
                    totalTokenCountElement.ValueKind == JsonValueKind.Number)
                {
                    totalTokensFromResponse = totalTokenCountElement.GetInt32();
                    await _tokenGeminiHelper.IncreaseTokenUsageAsync(topicId, totalTokensFromResponse);
                }
            }
            var rawText = root
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            if (string.IsNullOrWhiteSpace(rawText))
                return new(string.Empty, false);

            var cleaned = CleanMarkdownCodeBlock(rawText);

            return new(cleaned, false);
        }

        private string CleanMarkdownCodeBlock(string raw)
        {
            if (raw.StartsWith("```"))
            {
                // Cắt bỏ dòng đầu và dòng cuối
                var lines = raw.Split('\n');
                if (lines.Length >= 3)
                {
                    return string.Join("\n", lines.Skip(1).Take(lines.Length - 2)).Trim();
                }
            }

            return raw.Trim(); // nếu không phải markdown thì vẫn trả kết quả sạch
        }
    }
} 