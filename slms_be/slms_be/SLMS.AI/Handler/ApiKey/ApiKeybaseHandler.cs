using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Encryption;
using SLMS.AI.Helper.TokenGemini;
using SLMS.Entity.EntityModel;
using System.Net;
using System.Text;
using System.Text.Json;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Handler.ApiKey
{
    public class ApiKeybaseHandler : BaseHandler
    {
        private readonly GeminiApiSettings _geminiApiSettings;
        protected readonly ApiKeyApiSettings _apiKeyApiSettings;
        private readonly TokenGeminiHelper _tokenGeminiHelper;
        protected readonly IHttpClientFactory _httpClientFactory;
        private readonly HttpClient _httpClient;

        public ApiKeybaseHandler(
            IUnitOfWork unitOfWork,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            TokenGeminiHelper tokenGeminiHelper,
            IHttpClientFactory httpClientFactory) : base(unitOfWork)
        {
            _apiKeyApiSettings = apiKeyApiSettings.Value;
            _geminiApiSettings = geminiApiSettings.Value;
            _tokenGeminiHelper = tokenGeminiHelper;
            _httpClientFactory = httpClientFactory;
            _httpClient = _httpClientFactory.CreateClient();
        }

        protected string Key => _apiKeyApiSettings.Key;
        protected string IV => _apiKeyApiSettings.IV;
        protected string BaseUrl => _geminiApiSettings.BaseUrl;
        protected string ModelName => _geminiApiSettings.ModelName;
        public async Task<ApiKeys?> GetAvailableGeminiApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
               .Where(x => x.Note == "Gemini")
               .FirstOrDefaultAsync();
            return availableKey;
        }

        // Generic method for calling APIs
        protected async Task<HttpResponseMessage> CallApiYoutubeAsync(ApiKeys apiEntity, string baseTestUrl)
        {
            var apiKeyDecrypt = EncryptionHelper.Decrypt(apiEntity.ApiKey, Key, IV);
            var testUrl = $"{baseTestUrl}&key={apiKeyDecrypt}";

            using var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            return await httpClient.GetAsync(testUrl);
        }

        // Specific method for RapidAPI services (TikTok, Google News)
        protected async Task<HttpResponseMessage> CallRapidApiAsync(ApiKeys apiEntity, string testUrl, string hostHeader)
        {
            var apiKeyDecrypt = EncryptionHelper.Decrypt(apiEntity.ApiKey, Key, IV);

            using var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            var request = new HttpRequestMessage(HttpMethod.Get, testUrl);
            request.Headers.Add("x-rapidapi-host", hostHeader);
            request.Headers.Add("x-rapidapi-key", apiKeyDecrypt);

            return await httpClient.SendAsync(request);
        }

        // Specific method for Apify API
        protected async Task<HttpResponseMessage> CallApifyApiAsync(ApiKeys apiEntity, string baseTestUrl)
        {
            var apiKeyDecrypt = EncryptionHelper.Decrypt(apiEntity.ApiKey, Key, IV);
            var testUrl = $"{baseTestUrl}?token={apiKeyDecrypt}&limit=1";

            using var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30);

            return await httpClient.GetAsync(testUrl);
        }

        protected async Task<(string, bool)> SendPromptToGeminiAsync(string prompt)
        {
            var availablekey = await GetAvailableGeminiApiKeyAsync();

            var geminiApiKeyDecrypt = EncryptionHelper.Decrypt(availablekey.ApiKey, Key, IV);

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

            var json = JsonSerializer.Serialize(requestBody);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var url = $"{BaseUrl}models/{ModelName}:generateContent?key={geminiApiKeyDecrypt}";

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = httpContent
                };

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.TooManyRequests ||
                        response.StatusCode == HttpStatusCode.Forbidden ||
                        response.StatusCode == HttpStatusCode.Unauthorized)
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

                // Handle token usage
                if (root.TryGetProperty("usageMetadata", out var usageMetadataElement))
                {
                    if (usageMetadataElement.TryGetProperty("totalTokenCount", out var totalTokenCountElement) &&
                        totalTokenCountElement.ValueKind == JsonValueKind.Number)
                    {
                        int totalTokensFromResponse = totalTokenCountElement.GetInt32();
                        availablekey.QuotaUsed += totalTokensFromResponse;
                        _unitOfWork.ApiKey.Update(availablekey);
                        await _unitOfWork.CommitAsync();    
                    }
                }

                // Extract response text
                if (root.TryGetProperty("candidates", out var candidatesElement) &&
                    candidatesElement.GetArrayLength() > 0)
                {
                    var firstCandidate = candidatesElement[0];
                    if (firstCandidate.TryGetProperty("content", out var contentElement) &&
                        contentElement.TryGetProperty("parts", out var partsElement) &&
                        partsElement.GetArrayLength() > 0)
                    {
                        var firstPart = partsElement[0];
                        if (firstPart.TryGetProperty("text", out var textElement))
                        {
                            var rawText = textElement.GetString();
                            if (!string.IsNullOrWhiteSpace(rawText))
                            {
                                var cleaned = CleanMarkdownCodeBlock(rawText);
                                return new(cleaned, false);
                            }
                        }
                    }
                }

                return new(string.Empty, false);
            }
            catch (HttpRequestException)
            {
                return new(string.Empty, true);
            }
            catch (TaskCanceledException)
            {
                return new(string.Empty, true);
            }
            catch (JsonException)
            {
                return new(string.Empty, false);
            }
            catch
            {
                return new(string.Empty, true);
            }
        }

        private string CleanMarkdownCodeBlock(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return string.Empty;

            if (raw.StartsWith("```"))
            {
                var lines = raw.Split('\n');
                if (lines.Length >= 3)
                {
                    return string.Join("\n", lines.Skip(1).Take(lines.Length - 2)).Trim();
                }
            }

            return raw.Trim();
        }
    }
}