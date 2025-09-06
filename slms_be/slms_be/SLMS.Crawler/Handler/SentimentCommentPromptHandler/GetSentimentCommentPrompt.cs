using AutoMapper;
using MediatR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Crawler.Handler.SentimentCommentPromptHandler
{
    public class GetSentimentCommentPrompt : SentimentCommentPromptBaseHandler
        //,IRequestHandler<SentimentCommentPromptCommand, SentimentCommentPromptViewModel>
    {
        private readonly IMapper _mapper;

        public GetSentimentCommentPrompt(IUnitOfWork unitOfWork, HttpClient httpClient,
             IOptions<GeminiApiSettings> geminiApiSettings,
             IMapper mapper)
         : base(unitOfWork, httpClient, geminiApiSettings)
        {
            _mapper = mapper;
        }

        //public async Task<SentimentCommentPromptViewModel> Handle(SentimentCommentPromptCommand request, CancellationToken cancellationToken)
        //{
        //    // 1. Build JSON input gửi Gemini
        //    var geminiInput = new
        //    {
        //        viewCount = request.ViewCount?.ToString("N0", CultureInfo.InvariantCulture),
        //        likeCount = request.LikeCount?.ToString("N0", CultureInfo.InvariantCulture),
        //        commentCount = request.CommentCount?.ToString("N0", CultureInfo.InvariantCulture),
        //        items = request.Comments.ToDictionary(
        //            c => c.Id.ToString(),
        //            c => new { c.Content, c.ReactionCount }
        //        )
        //    };

        //    var jsonInput = JsonSerializer.Serialize(geminiInput, new JsonSerializerOptions
        //    {
        //        WriteIndented = true
        //    });

        //    // 2. Gửi prompt đến Gemini
        //   var prompt = GeminiCommentPrompt.AnalizeCommentSentiment(jsonInput);
        //    var geminiResponse = await SendPromptToGeminiAsync(prompt);

        //    if (string.IsNullOrWhiteSpace(geminiResponse))
        //        throw new Exception("Gemini did not return a valid response.");

        //    using var document = JsonDocument.Parse(geminiResponse);
        //    var root = document.RootElement;

        //    // 3. Parse kết quả phân tích sentiment
        //    var commentSentiments = new List<CommentSentiment>();

        //    if (root.TryGetProperty("commentSentiment", out var commentSentimentJson))
        //    {
        //        foreach (var prop in commentSentimentJson.EnumerateObject())
        //        {
        //            if (!Guid.TryParse(prop.Name, out var commentId)) continue;

        //            var original = request.Comments.FirstOrDefault(c => c.Id == commentId);
        //            if (original == null) continue;

        //            if (prop.Value.TryGetProperty("sentiment", out var sentimentJson) &&
        //                sentimentJson.ValueKind == JsonValueKind.Number)
        //            {
        //                int sentimentValue = sentimentJson.GetInt32();
        //                if (Enum.IsDefined(typeof(Sentiment), sentimentValue))
        //                {
        //                    commentSentiments.Add(new CommentSentiment
        //                    {
        //                        Id = commentId,
        //                        Content = original.Content,
        //                        ReactionCount = original.ReactionCount,
        //                        sentiment = (Sentiment)sentimentValue
        //                    });
        //                }
        //            }
        //        }
        //    }

        //    // 4. Parse hiệu ứng truyền thông
        //    MediaEffectResponse effectiveness = null;
        //    if (root.TryGetProperty("communicationEffectiveness", out var effectivenessJson))
        //    {
        //        effectiveness = new MediaEffectResponse
        //        {
        //            MediaEffect = (Sentiment)effectivenessJson.GetProperty("MediaEffect").GetInt32(),
        //            Summary = effectivenessJson.GetProperty("Summary").GetString()
        //        };
        //    }

        //    // 5. Trả kết quả
        //    return new SentimentCommentPromptViewModel
        //    {
        //        CommentSentiment = commentSentiments,
        //        CommunicationEffectiveness = effectiveness
        //    };
        //}


    //    protected async Task<string> SendPromptToGeminiAsync(string prompt)
    //    {
    //        var apiKey = ApiKey;
    //        var apiUrl = BaseUrl;
    //        var model = ModelName;

    //        var requestBody = new
    //        {
    //            contents = new[]
    //            {
    //        new
    //        {
    //            parts = new[]
    //            {
    //                new { text = prompt }
    //            }
    //        }
    //    }
    //        };

    //        var json = JsonSerializer.Serialize(requestBody);
    //        var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

    //        var url = $"{apiUrl}models/{model}:generateContent?key={apiKey}";

    //        using var request = new HttpRequestMessage(HttpMethod.Post, url)
    //        {
    //            Content = httpContent
    //        };

    //        var response = await _httpClient.SendAsync(request);

    //        if (!response.IsSuccessStatusCode)
    //        {
    //            var errorContent = await response.Content.ReadAsStringAsync();
    //            throw new Exception($"Gemini API call failed: {response.StatusCode}, {errorContent}");
    //        }

    //        var responseContent = await response.Content.ReadAsStringAsync();

    //        using var document = JsonDocument.Parse(responseContent);
    //        var root = document.RootElement;

    //        var rawText = root
    //            .GetProperty("candidates")[0]
    //            .GetProperty("content")
    //            .GetProperty("parts")[0]
    //            .GetProperty("text")
    //            .GetString();

    //        if (string.IsNullOrWhiteSpace(rawText))
    //            return string.Empty;

    //        // ✅ Xử lý loại bỏ dấu markdown như ```json ... ```
    //        var cleaned = CleanMarkdownCodeBlock(rawText);

    //        return cleaned;
    //    }

    //    private string CleanMarkdownCodeBlock(string raw)
    //    {
    //        if (raw.StartsWith("```"))
    //        {
    //            // Cắt bỏ dòng đầu và dòng cuối
    //            var lines = raw.Split('\n');
    //            if (lines.Length >= 3)
    //            {
    //                return string.Join("\n", lines.Skip(1).Take(lines.Length - 2)).Trim();
    //            }
    //        }

    //        return raw.Trim(); // nếu không phải markdown thì vẫn trả kết quả sạch
    //    }

    }
}
