using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using SLMS.AI.Command.GeminiPrompt;
using SLMS.AI.Helper.ApiKey;
using SLMS.AI.Helper.Constant;
using SLMS.AI.Helper.Encryption;
using SLMS.AI.Helper.Notification;
using SLMS.AI.Helper.TokenGemini;
using SLMS.AI.ViewModel.GeminiPrompt;
using SLMS.Entity.EntityModel;
using StackExchange.Redis;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.AI.Handler.Gemini.GeminiYoutube
{
    public class GetSentimentYoutubeBaseHandler : BaseHandler
    {
        protected readonly GeminiApiSettings _geminiApiSettings;
        protected readonly ApiKeyApiSettings _apiKeyApiSettings;
        private readonly ILogger<GetSentimentYoutubeBaseHandler> _logger;
        protected readonly HttpClient _httpClient;
        private readonly SendNotification _sendNotification;
        private readonly TokenGeminiHelper _tokenGeminiHelper;
        private readonly IDatabase _redis;
        public GetSentimentYoutubeBaseHandler(
            IUnitOfWork unitOfWork,
            IOptions<GeminiApiSettings> geminiApiSettings,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            HttpClient httpClient,
            SendNotification sendNotification,
            TokenGeminiHelper tokenGeminiHelper,
            IConnectionMultiplexer redis,
            ILogger<GetSentimentYoutubeBaseHandler> logger
           ) : base(unitOfWork)
        {
            _apiKeyApiSettings = apiKeyApiSettings.Value;
            _geminiApiSettings = geminiApiSettings.Value;
            _httpClient = httpClient;
            _sendNotification = sendNotification;
            _tokenGeminiHelper = tokenGeminiHelper;
            _redis = redis.GetDatabase();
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



        protected async Task<(SentimentCommentPromptViewModel, bool)> GetSentimentComment(SentimentCommentPromptCommand request, Guid topicId, Guid userId)
        {
            // 1. Chuẩn bị dữ liệu gửi đến Gemini
            var geminiInput = new
            {
                viewCount = request.ViewCount?.ToString("N0", CultureInfo.InvariantCulture),
                likeCount = request.LikeCount?.ToString("N0", CultureInfo.InvariantCulture),
                commentCount = request.CommentCount?.ToString("N0", CultureInfo.InvariantCulture),
                items = request.Comments
                    .Where(c => c.Id != Guid.Empty)
                    .ToDictionary(
                        c => c.Id.ToString(),
                        c => new { c.Content, c.ReactionCount }
                    )
            };

            // 2. Build JSON và prompt
            var jsonInput = System.Text.Json.JsonSerializer.Serialize(geminiInput, new JsonSerializerOptions { WriteIndented = true });
            var settingPrompt = await _unitOfWork.Setting
                .GetQueryable()
                .FirstOrDefaultAsync(x => x.Type.ToLower() == "comment sentiment");

            if (settingPrompt == null || string.IsNullOrWhiteSpace(settingPrompt.Content))
                throw new Exception("Không tìm thấy template prompt cho comment sentiment.");

            string prompt = settingPrompt.Content.Replace("{htmlContent}", jsonInput);
            Console.WriteLine("comment sentiment prompt:\n" + prompt);

            var (geminiResponse, isExceeded) = await SendPromptToGeminiAsync(prompt, topicId, userId);
            if (isExceeded)
            {
                return new(new SentimentCommentPromptViewModel(), true);
            }
            if (string.IsNullOrWhiteSpace(geminiResponse))
                throw new Exception("Gemini không trả về phản hồi hợp lệ.");

            // ⚠️ Fix malformed Unicode escapes before parsing
            string cleanedResponse = FixMalformedUnicodeEscapes(geminiResponse);

            // Parse bằng Newtonsoft.Json
            JObject jsonObj;
            try
            {
                jsonObj = JsonConvert.DeserializeObject<JObject>(cleanedResponse);
            }
            catch (JsonReaderException ex)
            {
                _logger.LogError(ex, "[GetSentimentComment] JSON parse failed after cleanup:\n{GeminiResponse}", cleanedResponse);
                throw new Exception("Không thể parse JSON từ Gemini.");
            }

            Console.WriteLine("comment sentiment response:\n" + jsonObj.ToString());

            // 4. Parse commentSentiment
            var commentSentiments = new List<CommentSentiment>();
            if (jsonObj.TryGetValue("commentSentiment", out var sentimentToken) && sentimentToken is JObject sentimentObj)
            {
                foreach (var prop in sentimentObj.Properties())
                {
                    if (Guid.TryParse(prop.Name, out var guid))
                    {
                        var original = request.Comments.FirstOrDefault(c => c.Id == guid);
                        if (original != null && prop.Value["sentiment"] != null)
                        {
                            if (int.TryParse(prop.Value["sentiment"]?.ToString(), out int sentimentValue))
                            {
                                if (Enum.IsDefined(typeof(Sentiment), sentimentValue))
                                {
                                    commentSentiments.Add(new CommentSentiment
                                    {
                                        Id = guid,
                                        Content = original.Content,
                                        ReactionCount = original.ReactionCount,
                                        sentiment = (Sentiment)sentimentValue
                                    });
                                }
                            }
                        }
                    }
                }
            }

            return new(new SentimentCommentPromptViewModel
            {
                CommentSentiment = commentSentiments,
            }, false);
        }
        #region modify
        public virtual async Task<(string, bool)> SendPromptToGeminiAsync(string prompt, Guid topicId, Guid userId)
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
        #endregion
    }
}
