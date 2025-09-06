using Microsoft.Extensions.Options;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;

namespace SLMS.Crawler.Handler.SentimentCommentPromptHandler
{
    public class SentimentCommentPromptBaseHandler:BaseHandler
    {
        protected readonly GeminiApiSettings _geminiApiSettings;
        protected readonly HttpClient _httpClient;
        public SentimentCommentPromptBaseHandler(IUnitOfWork unitOfWork,
            HttpClient httpClient,
            IOptions<GeminiApiSettings> geminiApiSetting) : base(unitOfWork)
        {
            _httpClient = httpClient;
            _geminiApiSettings = geminiApiSetting.Value;
        }
        protected string ApiKey => _geminiApiSettings.ApiKey;
        protected string BaseUrl => _geminiApiSettings.BaseUrl;
        protected string ModelName => _geminiApiSettings.ModelName;
    }
}
