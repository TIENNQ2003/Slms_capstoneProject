using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SLMS.AI.Handler.Gemini.GeminiYoutube;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Encryption;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.Service.Interface.Notifications;
using SLMS.AI.ViewModel.GeminiPrompt;
using SLMS.Entity.EntityModel;
using System.Net;
using System.Text;
using System.Text.Json;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Handler.Gemini.GeminiMediaEffectSummary
{
    public class GeminiMediaEffectSummaryBaseHandler : BaseHandler
    {
        protected readonly GeminiApiSettings _geminiApiSettings;
        protected readonly ApiKeyApiSettings _apiKeyApiSettings;
        private readonly ILogger<GeminiMediaEffectSummaryBaseHandler> _logger;
        protected readonly HttpClient _httpClient;
        private readonly SendNotification _sendNotification;
        private readonly TokenGeminiHelper _tokenGeminiHelper;

        public GeminiMediaEffectSummaryBaseHandler(
             IUnitOfWork unitOfWork,
             IOptions<GeminiApiSettings> geminiApiSettings,
                 IOptions<ApiKeyApiSettings> apiKeyApiSettings,
             HttpClient httpClient,
             SendNotification sendNotification,
             TokenGeminiHelper tokenGeminiHelper
             ) : base(unitOfWork)
        {
            _apiKeyApiSettings = apiKeyApiSettings.Value;
            _geminiApiSettings = geminiApiSettings.Value;
            _httpClient = httpClient;
            _sendNotification = sendNotification;
            _tokenGeminiHelper = tokenGeminiHelper;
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

        protected async Task<(MediaEffectResponse?, bool)> GetMediaEffectSummary(MediaEffectPromptCommand command, Guid userId)
        {
            var post = await _unitOfWork.Post.GetQueryable().FirstOrDefaultAsync(x => x.Id == command.PostId);
            if (post == null)
            {
                Console.WriteLine($"[Gemini - GetMediaEffect Error]: Not found post");
                return new(null, false);
            }
            var sentimentNumbers = string.Join(",", command.Sentiments);

            var rawPrompt = _unitOfWork.Setting
                .GetQueryable()
                .FirstOrDefault(x => x.Type.Equals("media effect"))?
                .Content;

            if (string.IsNullOrWhiteSpace(rawPrompt)) return new(null, false);

            var promptDataJson = @$"
    {{
        ""mediaEffect"": {post.MediaEffectType},
        ""sentiments"": [{sentimentNumbers}],
        ""viewCount"": {post.ViewCount},
        ""reactionCount"": {post.ReactionCount},
        ""commentCount"": {post.CommentCount}
    }}";

            var finalPrompt = rawPrompt.Replace("{htmlContent}", promptDataJson);
            Console.WriteLine("final prompt: " + finalPrompt);

            try
            {
                var payload = new
                {
                    type = "media effect",
                    content = finalPrompt
                };

                var jsonRequest = JsonSerializer.Serialize(payload);
                var (jsonResponse, isExceeded) = await SendPromptToGeminiAsync(jsonRequest, post.TopicId, userId);

                if (isExceeded)
                {
                    return new(null, true);
                }

                var doc = JsonDocument.Parse(jsonResponse);
                var root = doc.RootElement;

                // Truy cập từng phần trong summary object
                if (!root.TryGetProperty("summary", out var summaryElement) || summaryElement.ValueKind != JsonValueKind.Object)
                {
                    Console.WriteLine("[Gemini - GetMediaEffect Error] summary is missing or not an object.");
                    return new(null, false);
                }

                var overall = summaryElement.GetProperty("overallAssessment").GetString();
                var sentiment = summaryElement.GetProperty("sentimentAnalysis").GetString();
                var viral = summaryElement.GetProperty("viralPotential").GetString();
                var recommend = summaryElement.GetProperty("recommendations").GetString();

                // Gộp thành 1 đoạn văn
                var fullSummary = $"{overall}\n\n{sentiment}\n\n{viral}\n\n{recommend}";

                // Gán vào post
                post.MediaEffectSummary = fullSummary;
                _unitOfWork.Post.Update(post);
                await _unitOfWork.CommitAsync();

                return new(new MediaEffectResponse
                {
                    Summary = fullSummary
                }, false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Gemini - GetMediaEffect Error] {ex.Message}");
                return new(null, false);
            }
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
        protected Dictionary<Guid, int> ParseSentimentResult(string json)
        {
            var result = new Dictionary<Guid, int>();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.TryGetProperty("sentiments", out var sentimentsProp))
            {
                foreach (var prop in sentimentsProp.EnumerateObject())
                {
                    if (Guid.TryParse(prop.Name, out var postId) && prop.Value.TryGetInt32(out var sentiment))
                    {
                        result[postId] = sentiment;
                    }
                }
            }

            return result;
        }
        protected List<int> ExtractSentimentDistribution(List<CommentSentiment> comments)
        {
            return comments.Select(c => (int)c.sentiment).ToList();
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

        /// <summary>
        /// Fixes malformed Unicode escape sequences in JSON strings
        /// </summary>
        /// <param name="jsonString">The JSON string that may contain malformed Unicode escapes</param>
        /// <returns>A cleaned JSON string with fixed Unicode escapes</returns>
        private string FixMalformedUnicodeEscapes(string jsonString)
        {
            if (string.IsNullOrEmpty(jsonString))
                return jsonString;

            var result = new StringBuilder(jsonString.Length);

            for (int i = 0; i < jsonString.Length; i++)
            {
                if (jsonString[i] == '\\' && i + 1 < jsonString.Length && jsonString[i + 1] == 'u')
                {
                    // Check if we have a valid Unicode escape sequence
                    if (i + 5 < jsonString.Length)
                    {
                        string hexPart = jsonString.Substring(i + 2, 4);
                        if (IsValidHex(hexPart))
                        {
                            // Valid Unicode escape, keep as is
                            result.Append(jsonString.Substring(i, 6));
                            i += 5; // Skip the next 5 characters
                            continue;
                        }
                    }

                    // Malformed Unicode escape - let's see what we have
                    int endIndex = i + 2;
                    while (endIndex < jsonString.Length &&
                           endIndex < i + 6 &&
                           IsHexDigit(jsonString[endIndex]))
                    {
                        endIndex++;
                    }

                    if (endIndex > i + 2)
                    {
                        // We have some hex digits, pad with zeros if needed
                        string partialHex = jsonString.Substring(i + 2, endIndex - i - 2);
                        string paddedHex = partialHex.PadRight(4, '0');
                        result.Append("\\u" + paddedHex);
                        i = endIndex - 1;
                    }
                    else
                    {
                        // No hex digits, escape the backslash
                        result.Append("\\\\u");
                        i += 1;
                    }
                }
                else
                {
                    result.Append(jsonString[i]);
                }
            }

            return result.ToString();
        }

        /// <summary>
        /// Checks if a string contains only valid hexadecimal characters
        /// </summary>
        private bool IsValidHex(string hex)
        {
            return hex.Length == 4 && hex.All(IsHexDigit);
        }

        /// <summary>
        /// Checks if a character is a valid hexadecimal digit
        /// </summary>
        private bool IsHexDigit(char c)
        {
            return (c >= '0' && c <= '9') ||
                   (c >= 'A' && c <= 'F') ||
                   (c >= 'a' && c <= 'f');
        }
    }
}
