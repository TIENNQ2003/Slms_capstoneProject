using AutoMapper;
using MediatR;
using SLMS.Crawler.Helper.Constant.CrawlerGoogle;
using SLMS.Entity.EntityModel;
using Training.Data.Infrastructure.Interfaces;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using SLMS.Crawler.Command.CrawlerGoogle;
using SLMS.Crawl.ViewModel.CrawlerGoogle;
using SLMS.Crawler.Service.Interface.Kafka;
using SLMS.Crawler.ViewModel.Kafka;
using SLMS.Crawler.ViewModel.Posts;
using SLMS.Crawler.ViewModel.CrawlerGoogle;
using FuzzySharp;
using StackExchange.Redis;
using SLMS.Crawler.Helper.CrawlingStatus;
using SLMS.Crawler.Helper.Encryption;
using SLMS.Crawler.Helper.ApiKey;
using SLMS.Crawler.Helper.Quota;
using SLMS.Crawler.Helper.RequestGoogle;
using SLMS.Crawler.Helper.Notification;
using Org.BouncyCastle.Asn1.Ocsp;
using Training.Data.Infrastructure.Implementation;
//using SLMS.Crawler.Helper.CalculateCostCrawler;

namespace SLMS.Crawler.Handler.CrawlerGoogle
{
    public class SearchGoogleNewsHandler : IRequestHandler<SearchGoogleNewsQuery, CrawlerGoogleResponse<List<PostViewModel>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<SearchGoogleNewsHandler> _logger;
        private readonly GoogleApiSettings _googleApiSettings;
        private readonly GoogleRapidApiSettings _rapidApiSettings;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apifyToken;
        private readonly string _apifyActorId;
        private readonly IEventBusProducerService _kafkaProducerService;
        public readonly KafkaSettingsViewModel _kafka;
        private readonly IConnectionMultiplexer _redisConn;
        protected readonly ApiKeyApiSettings _apiKeyApiSettings;
        private readonly CrawlingStatusHelper _crawlingStatusHelper;
        private readonly ApiKeyUsageHelper _apiKeyUsageHelper;
        private readonly CalculateRequestGoogle _calculateRequestGoogle;
        private readonly SendNotification _sendNotification;

        // API Key fields accessible from any method
        private ApiKeys? _googleNewsApiKeyEntity;
        private ApiKeys? _apifyApiKeyEntity;

        public SearchGoogleNewsHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<SearchGoogleNewsHandler> logger,
            IOptions<GoogleApiSettings> googleApiSettings,
            IOptions<GoogleRapidApiSettings> rapidApiSettings,
            IHttpClientFactory httpClientFactory,
            IEventBusProducerService kafkaProducerService,
            IOptions<KafkaSettingsViewModel> kafkaOptions,
            IOptions<ApifySettings> apifyOptions,
            IOptions<ApiKeyApiSettings> apiKeyApiSettings,
            IConnectionMultiplexer redisConn,
            CrawlingStatusHelper crawlingStatusHelper,
            ApiKeyUsageHelper apiKeyUsageHelper,
            CalculateRequestGoogle calculateRequestGoogle,
            SendNotification sendNotification)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _apiKeyApiSettings = apiKeyApiSettings.Value;
            _googleApiSettings = googleApiSettings.Value;
            _rapidApiSettings = rapidApiSettings.Value;
            _httpClientFactory = httpClientFactory;
            _kafkaProducerService = kafkaProducerService;
            _kafka = kafkaOptions.Value;
            _apifyToken = apifyOptions.Value.Token;
            _apifyActorId = apifyOptions.Value.ActorId;
            _redisConn = redisConn;
            _crawlingStatusHelper = crawlingStatusHelper;
            _apiKeyUsageHelper = apiKeyUsageHelper;
            _calculateRequestGoogle = calculateRequestGoogle;
            _sendNotification = sendNotification;
        }
        protected string Key => _apiKeyApiSettings.Key;
        protected string IV => _apiKeyApiSettings.IV;

        public async Task<ApiKeys?> GetAvailableGeminiApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
               .Where(x => x.Note == "Gemini" && x.Status != ApikeyStatus.Exceeded)
               .FirstOrDefaultAsync();
            return availableKey;
        }

        public async Task<ApiKeys?> GetAvailableGoogleNewsApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Status != ApikeyStatus.Exceeded
                    && x.Note.Equals("News scraper")
                    && (x.ExpiresAt == null || x.ExpiresAt > DateTime.Now))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                return availableKey;
            }
            return null;
        }

        public async Task<ApiKeys?> GetAvailableApifyApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Status != ApikeyStatus.Exceeded
                    && x.Note.Equals("Apify crawl")
                    && (x.ExpiresAt == null || x.ExpiresAt > DateTime.Now))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                return availableKey;
            }
            return null;
        }
        public async Task<CrawlerGoogleResponse<List<PostViewModel>>> Handle(SearchGoogleNewsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, 0);
                var topic = await GetTopic(request.TopicId);
                if (topic == null)
                {
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    return Fail("Topic not found.");
                }
                _googleNewsApiKeyEntity = await GetAvailableGoogleNewsApiKeyAsync();
                _apifyApiKeyEntity = await GetAvailableApifyApiKeyAsync();
                var geminiApiEntity = await GetAvailableGeminiApiKeyAsync();

                if (geminiApiEntity == null || string.IsNullOrEmpty(geminiApiEntity.ApiKey))
                {
                    var userIds = await _unitOfWork.User.GetQueryable().Where(x => x.IsActive && (x.IsAdmin == true || x.Id == topic.UserId)).Select(x => x.Id).ToListAsync();
                    var notification = new ViewModel.Notifications.NotificationKafka
                    {
                        Title = "Cảnh báo",
                        Message = $"Gemini api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                        MessageCode = "Notification",
                        SentDate = DateTime.Now,
                        NotificationType = NotificationTypeEnum.Alert,
                        Link = "",
                        UserIds = userIds,
                        Data = "",
                    };
                    var geminiToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                   .FirstOrDefaultAsync(x => x.Note.Equals("Gemini"));

                    if (geminiToUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        geminiToUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(geminiToUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    else
                    {
                        await _sendNotification.SendNotificationToUser(notification);
                    }
                    await _crawlingStatusHelper.ResetCrawlCountAndUpdateTopicStatusAsync(request.TopicId);
                    return new CrawlerGoogleResponse<List<PostViewModel>>();
                }

                if (_googleNewsApiKeyEntity == null || string.IsNullOrEmpty(_googleNewsApiKeyEntity.ApiKey))
                {
                    //var notification = new ViewModel.Notifications.NotificationKafka
                    //{
                    //    Title = "Có lỗi xảy ra khi thu thập chuyên đề.",
                    //    Message = $"Google api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                    //    MessageCode = "Notification",
                    //    SentDate = DateTime.Now,
                    //    NotificationType = NotificationTypeEnum.Alert,
                    //    Link = "",
                    //    UserIds = new List<Guid> { topic.UserId },
                    //    Data = "",
                    //};
                    var gooleNewsToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                    .FirstOrDefaultAsync(x => x.Note.Equals("News scraper"));

                    if (gooleNewsToUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        gooleNewsToUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(gooleNewsToUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    //await _sendNotification.SendNotificationToUser(notification);
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    return new CrawlerGoogleResponse<List<PostViewModel>>();
                }
                var googleNewsApiKeyDecrypt = EncryptionHelper.Decrypt(_googleNewsApiKeyEntity.ApiKey, Key, IV);

                if (_apifyApiKeyEntity == null || string.IsNullOrEmpty(_apifyApiKeyEntity.ApiKey))
                {
                    //var notification = new ViewModel.Notifications.NotificationKafka
                    //{
                    //    Title = "Cảnh báo",
                    //    Message = $"Apify api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                    //    MessageCode = "Notification",
                    //    SentDate = DateTime.Now,
                    //    NotificationType = NotificationTypeEnum.Alert,
                    //    Link = "",
                    //    UserIds = new List<Guid> { topic.UserId },
                    //    Data = "",
                    //};
                    var apifyToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                 .FirstOrDefaultAsync(x => x.Note.Equals("Apify crawl"));
                    if (apifyToUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        apifyToUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(apifyToUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    //await _sendNotification.SendNotificationToUser(notification);
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    return new CrawlerGoogleResponse<List<PostViewModel>>();
                }
                var apifyApiKeyDecrypt = EncryptionHelper.Decrypt(_apifyApiKeyEntity.ApiKey, Key, IV);

                var keywords = await GetKeywords(request.TopicId);
                if (!keywords.Any())
                {
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    return Success("No keywords found for the specified topic.", new List<PostViewModel>());
                }
                var site = await GetSite(request.ObjectId);
                var (newsList, isExceeded) = await GetNewsFromRapidApi(keywords, site, request.PublishedDateAfter, googleNewsApiKeyDecrypt, topic);
                if (isExceeded)
                {
                    //var notification = new ViewModel.Notifications.NotificationKafka
                    //{
                    //    Title = "Có lỗi xảy ra khi thu thập chuyên đề.",
                    //    Message = $"Google api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                    //    MessageCode = "Notification",
                    //    SentDate = DateTime.Now,
                    //    NotificationType = NotificationTypeEnum.Alert,
                    //    Link = "",
                    //    UserIds = new List<Guid> { topic.UserId },
                    //    Data = "",
                    //};
                    var gooleNewsToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                    .FirstOrDefaultAsync(x => x.Note.Equals("News scraper"));

                    if (gooleNewsToUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        gooleNewsToUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(gooleNewsToUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    //await _sendNotification.SendNotificationToUser(notification);
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    return new CrawlerGoogleResponse<List<PostViewModel>>();
                }
                if (!newsList.Any())
                {
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    return Success("No news results found.", new List<PostViewModel>());
                }
                var filteredNews = FilterNewsByKeywords(newsList, keywords);
                if (!filteredNews.Any())
                {
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    return Success("No news results found after filtering.", new List<PostViewModel>());
                }
                if (request.ObjectId == null)
                {
                    if (!string.IsNullOrEmpty(request.MaxPostPerCrawlTopic))
                    {
                        filteredNews = filteredNews.Take(int.Parse(request.MaxPostPerCrawlTopic)).ToList();
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(request.MaxPostPerObject))
                    {
                        int maxPerObject = int.Parse(request.MaxPostPerObject);
                        filteredNews = filteredNews
                            .GroupBy(n => n.Source)
                            .SelectMany(g => g.Take(maxPerObject))
                            .ToList();
                    }
                }
                var (postsToInsert, isApifyExceeded) = await BuildPosts(filteredNews, request, topic, apifyApiKeyDecrypt);
                if (isApifyExceeded)
                {
                    //var notification = new ViewModel.Notifications.NotificationKafka
                    //{
                    //    Title = "Cảnh báo",
                    //    Message = $"Apify api của bạn đã hết hạn. Vui lòng kiểm tra lại api.",
                    //    MessageCode = "Notification",
                    //    SentDate = DateTime.Now,
                    //    NotificationType = NotificationTypeEnum.Alert,
                    //    Link = "",
                    //    UserIds = new List<Guid> { topic.UserId },
                    //    Data = "",
                    //};
                    var apifyToUpdate = await _unitOfWork.ApiKey.GetQueryable()
                 .FirstOrDefaultAsync(x => x.Note.Equals("Apify crawl"));
                    if (apifyToUpdate.Status != ApikeyStatus.Exceeded)
                    {
                        apifyToUpdate.Status = ApikeyStatus.Exceeded;
                        _unitOfWork.ApiKey.Update(apifyToUpdate);
                        await _unitOfWork.CommitAsync();
                    }
                    //await _sendNotification.SendNotificationToUser(notification);
                    await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                    return new CrawlerGoogleResponse<List<PostViewModel>>();
                }

                var viewModelList = postsToInsert.Select(x => new PostViewModel
                {
                    Id = x.Id
                }).ToList();

                await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, -2);
                if (viewModelList.Any())
                {
                    return Success($"Successfully scraped and saved {viewModelList.Count} Google News articles.", viewModelList);
                }
                else
                {

                    return Success("Không có bài viết nào được thu thập nội dung thực tế từ Apify.", new List<PostViewModel>());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in SearchGoogleNewsHandler: {ex.Message}");
                return Fail($"An error occurred: {ex.Message}");
            }
        }

        private async Task<Topics> GetTopic(Guid topicId)
        {
            return await _unitOfWork.Topic.FindAll(t => t.Id == topicId).FirstOrDefaultAsync();
        }

        private async Task<List<string>> GetKeywords(Guid topicId)
        {
            return await _unitOfWork.TopicKeyWord.FindAll(tk => tk.TopicId == topicId && tk.IsActive == true).Select(tk => tk.Keywords).ToListAsync();
        }

        private async Task<string> GetSite(Guid? objectId)
        {
            if (!objectId.HasValue) return string.Empty;
            var obj = await _unitOfWork.Object.FindAll(o => o.Id == objectId.Value).FirstOrDefaultAsync();
            if (obj != null && !string.IsNullOrWhiteSpace(obj.Url))
                return Regex.Replace(obj.Url, @"^https?://", string.Empty);
            return string.Empty;
        }

        private List<RapidApiNewsResult> FilterNewsByKeywords(List<RapidApiNewsResult> news, List<string> keywords, int threshold = 80)
        {
            // int requiredMatches = (int)Math.Ceiling(keywords.Count * 0.5);
            int requiredMatches = 1;

            return news.Where(article =>
            {
                string text = $"{article.Title ?? ""} {article.Snippet ?? ""}".ToLowerInvariant().Trim();

                if (string.IsNullOrWhiteSpace(text))
                    return false;

                int matchCount = keywords.Count(keyword =>
                {
                    int score = Fuzz.TokenSetRatio(keyword.ToLowerInvariant(), text);
                    return score >= threshold;
                });

                return matchCount >= requiredMatches;
            }).ToList();
        }


        private async Task<(List<RapidApiNewsResult>, bool)> GetNewsFromRapidApi(List<string> keywords,
            string site,
            DateTime? publishedDateAfter,
            string googleNewsApiKeyEntity,
            Topics topic)
        {
            var httpClient = _httpClientFactory.CreateClient();
            var result = new List<RapidApiNewsResult>();
            var hashSet = new HashSet<string>();
            foreach (var keyword in keywords)
            {
                try
                {
                    var query = keyword.Trim();
                    if (string.IsNullOrWhiteSpace(query)) continue;
                    var url = $"https://real-time-news-data.p.rapidapi.com/search?query={Uri.EscapeDataString(query)}&limit=500&country=VN&lang=vi";
                    if (!string.IsNullOrWhiteSpace(site))
                        url += $"&source={Uri.EscapeDataString(site)}";
                    if (publishedDateAfter.HasValue)
                    {
                        var days = (DateTime.UtcNow - publishedDateAfter.Value).TotalDays;
                        if (days <= 7)
                            url += "&time_published=7d";
                    }
                    var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
                    requestMessage.Headers.Add("x-rapidapi-host", "real-time-news-data.p.rapidapi.com");
                    requestMessage.Headers.Add("x-rapidapi-key", googleNewsApiKeyEntity);
                    var response = await httpClient.SendAsync(requestMessage);
                    if (response.StatusCode == System.Net.HttpStatusCode.Forbidden || response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        return new(new List<RapidApiNewsResult>(), true);
                    }
                    var jsonString = await response.Content.ReadAsStringAsync();
                    dynamic apiResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonString);
                    if (apiResponse?.status == "OK" && apiResponse?.data != null)
                    {

                        await _calculateRequestGoogle.IncreaseTopicGoogleRapidRequest(topic.Id, 1);

                        foreach (var item in apiResponse.data)
                        {
                            DateTime? published = null;
                            if (item.published_datetime_utc != null)
                            {
                                DateTime dt;
                                if (DateTime.TryParse((string)item.published_datetime_utc, out dt))
                                    published = dt;
                            }
                            if (publishedDateAfter.HasValue && published.HasValue && published.Value < publishedDateAfter.Value)
                                continue;
                            var link = (string)item.link;
                            if (hashSet.Contains(link)) continue;
                            hashSet.Add(link);
                            result.Add(new RapidApiNewsResult
                            {
                                Title = (string)item.title,
                                Link = link,
                                Source = (string)item.source_name,
                                Snippet = (string)item.snippet,
                                Date = published ?? DateTime.MinValue,
                                PublicationId = Guid.NewGuid().ToString(),
                                AuthorImageUrl = item.source_favicon_url != null ? (string)item.source_logo_url : ""
                            });
                        }
                    }
                    else
                    {
                        _logger.LogWarning($"[RapidAPI] Request failed with status code: {response.StatusCode} for keyword: {keyword}");
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"[GetNewsFromRapidApi] Error with keyword '{keyword}': {ex.Message}");
                }
            }
            return new(FilterNewsByKeywords(result, keywords), false);
        }

        private async Task<(List<SLMS.Entity.EntityModel.Posts>, bool)> BuildPosts(List<RapidApiNewsResult> newsList, SearchGoogleNewsQuery request, Topics topic, string apiKey)
        {
            var urls = newsList.Select(n => n.Link).Distinct().ToList();
            var allExistingPosts = await _unitOfWork.Post.FindAll(p => urls.Contains(p.OriginUrl)).ToListAsync();
            var urlsExistWithCurrentTopic = allExistingPosts.Where(p => p.TopicId == request.TopicId).Select(p => p.OriginUrl).ToHashSet();
            var urlToOtherTopicPost = allExistingPosts.Where(p => p.TopicId != request.TopicId).GroupBy(p => p.OriginUrl).ToDictionary(g => g.Key, g => g.First());
            var urlsToInsert = urls.Where(url => !urlsExistWithCurrentTopic.Contains(url)).ToList();

            var postsToInsert = newsList
        .Where(n => urlsToInsert.Contains(n.Link))
        .Select(n => new SLMS.Entity.EntityModel.Posts
        {
            Id = Guid.NewGuid(),
            Title = n.Title,
            OriginUrl = n.Link,
            OriginPostId = n.PublicationId ?? n.Link,
            TopicId = request.TopicId,
            ObjectId = request.ObjectId,
            SentimentType = SLMS.Entity.EntityModel.Sentiment.Neutral,
            Content = "",
            SummaryContent = null,
            ReactionCount = 0,
            ReactionDetail = "{}",
            PublishDate = n.Date,
            PostPlatform = SLMS.Entity.EntityModel.Platform.Website,
            AuthorImageUrl = n.AuthorImageUrl,
        })
        .ToList();

            if (postsToInsert.Any())
            {
                _unitOfWork.Post.Insert(postsToInsert);
                await _unitOfWork.CommitAsync();
                _logger.LogInformation($"[GoogleNews] Found {postsToInsert.Count} posts to insert for Topic {request.TopicId}");
                _logger.LogInformation($"[GoogleNews] Inserted {postsToInsert.Count} new posts to DB (không có nội dung).");
            }
            else
            {
                _logger.LogInformation($"[GoogleNews] No posts found for Topic {request.TopicId}");
            }




            //int successCrawlCount = 0;
            var db = _redisConn.GetDatabase();
            var semaphore = new System.Threading.SemaphoreSlim(3);
            foreach (var post in postsToInsert)
            {
                //var checkBalance = await _calculateCostCrawler.CheckBalanceEnoughAsync(topic.Id, postPricePerUnit);
                //if (!checkBalance)
                //{
                //    _logger.LogError("[STOP] User does not have enough balance to continue crawling Google post (Apify) - stopping before calling Apify");
                //    break;
                //}
                string rawContent = "";
                try
                {
                    var (crawlResult, isExceeded) = await ScrapeUrlWithApifyAsync(post.OriginUrl, topic.Id, apiKey);
                    if (crawlResult != null && crawlResult.success && !string.IsNullOrWhiteSpace(crawlResult.content))
                    {
                        rawContent = crawlResult.content;
                        //successCrawlCount++;
                        var message = new GoogleNewsCrawledMessage
                        {
                            Id = post.Id,
                            RawContent = rawContent,
                            TopicId = request.TopicId
                        };
                        string messageJson = JsonConvert.SerializeObject(message);
                        await _crawlingStatusHelper.DecreaseCrawlCountAndUpdateTopicStatusAsync(request.TopicId, 1);
                        await _kafkaProducerService.PublishRadomAsync("google-news-crawled", messageJson);
                        _logger.LogInformation($"[GoogleNews] Published post id {post.Id} to Kafka for extract.");
                    }
                    else
                    {
                        post.IsActive = false;
                        _unitOfWork.Post.Update(post);
                        await _unitOfWork.CommitAsync();
                        _logger.LogWarning($"[Apify] Could not get content for url: {post.OriginUrl}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"[Apify] Apify crawl failed for url: {post.OriginUrl}, ex: {ex.Message}");
                }
            }
            _logger.LogInformation($"[GoogleNews] Inserted {postsToInsert.Count} new posts to DB (có nội dung thực tế).");
            //if (successCrawlCount > 0)
            //{
            //    await _calculateCostCrawler.IncreaseTopicCost(topic.Id, postPricePerUnit * successCrawlCount, "Cộng chi phí thu thập Google post (Apify) theo chuyên đề " + topic.Name);
            //}
            return new(postsToInsert, false);
        }

        private async Task<(ApifyCrawlResult, bool)> ScrapeUrlWithApifyAsync(string url, Guid topicId, string apiKey)
        {
            var httpClient = _httpClientFactory.CreateClient();
            try
            {
                var input = new
                {
                    browserConfig = new GoogleApifyConfig.BrowserConfig(),
                    contentFilterConfig = new GoogleApifyConfig.ContentFilterConfig(),
                    crawlStrategy = "SimpleCrawlStrategy",
                    crawlerConfig = new GoogleApifyConfig.CrawlerConfig(),
                    deepCrawlConfig = new GoogleApifyConfig.DeepCrawlConfig(),
                    extractionSchema = new GoogleApifyConfig.ExtractionSchema(),
                    extractionStrategy = "SimpleExtractionStrategy",
                    llmConfig = new GoogleApifyConfig.LlmConfig(),
                    markdownConfig = new GoogleApifyConfig.MarkdownConfig(),
                    startUrls = new[] { new { url = url, method = "GET" } },
                    userAgentConfig = new GoogleApifyConfig.UserAgentConfig(),
                    session_id = ""
                };
                var jsonInput = Newtonsoft.Json.JsonConvert.SerializeObject(input);
                var content = new StringContent(jsonInput, System.Text.Encoding.UTF8, "application/json");
                using (var timeoutClient = new HttpClient())
                {
                    timeoutClient.Timeout = TimeSpan.FromSeconds(300);
                    _logger.LogInformation($"[Apify] Start to crawl url: {url}");
                    var runUrl = $"https://api.apify.com/v2/acts/{_apifyActorId}/run-sync-get-dataset-items?token={apiKey}";
                    var response = await timeoutClient.PostAsync(runUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogWarning($"[Apify] Crawl successfully for url: {url}");
                        await _calculateRequestGoogle.IncreaseTopicGoogleApifyRequest(topicId, 1);
                    }
                    else if ((int)response.StatusCode == 429)
                    {
                        return new(new ApifyCrawlResult { url = url, success = false, content = "Too Many Requests (429)" }, true);
                    }
                    else
                    {
                        _logger.LogWarning($"[Apify] Request failed with status code: {response.StatusCode} for url: {url}");
                        return new(new ApifyCrawlResult { url = url, success = false, content = $"Request failed with status code: {response.StatusCode}" }, false);
                    }
                    var jsonString = await response.Content.ReadAsStringAsync();
                    if (jsonString.Contains("actor-memory-limit-exceeded"))
                    {
                        _logger.LogError($"[Apify] Memory limit exceeded for url: {url}, response: {jsonString}");
                        return new(new ApifyCrawlResult { url = url, success = false, content = "Apify memory limit exceeded" }, false);
                    }
                    List<dynamic> items = null;
                    try
                    {
                        items = Newtonsoft.Json.JsonConvert.DeserializeObject<List<dynamic>>(jsonString);
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            dynamic errorObj = Newtonsoft.Json.JsonConvert.DeserializeObject(jsonString);
                            if (errorObj?.error != null && errorObj.error.type == "actor-memory-limit-exceeded")
                            {
                                _logger.LogError($"[Apify] Memory limit exceeded for url: {url}, response: {jsonString}");
                                return new(new ApifyCrawlResult { url = url, success = false, content = "Apify memory limit exceeded" }, false);
                            }
                        }
                        catch { }
                        _logger.LogError(ex, $"[Apify] Deserialize error for url: {url}, response: {jsonString}");
                        return new(new ApifyCrawlResult { url = url, success = false, content = "Deserialize error" }, false);
                    }
                    var item = items?.FirstOrDefault(i => (string)i.url == url);
                    string contentCheck = (string)(item?.data ?? item?.content);
                    bool isBotProtection = contentCheck != null && (contentCheck.Contains("Verifying you are human", StringComparison.OrdinalIgnoreCase)
                                        || contentCheck.Contains("needs to review the security of your connection", StringComparison.OrdinalIgnoreCase));
                    if (item != null && (item.data != null || item.content != null) && !isBotProtection)
                    {
                        return new(new ApifyCrawlResult { url = url, success = true, content = contentCheck }, false);
                    }
                    else
                    {
                        _logger.LogWarning($"[Apify] No usable content found for url: {url}, response: {jsonString}");
                        return new(new ApifyCrawlResult { url = url, success = false, content = "No usable content found" }, false);
                    }
                }
            }
            catch (HttpRequestException ex) when (ex.Message.Contains("429"))
            {
                _logger.LogWarning($"[Apify] Too Many Requests (429) exception for url: {url}. Exception: {ex.Message}");
                return new(new ApifyCrawlResult { url = url, success = false, content = "Too Many Requests (429)" }, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Apify] Request failed for url: {url}");
                return new(new ApifyCrawlResult { url = url, success = false, content = "Request failed" }, false);
            }
        }

        private CrawlerGoogleResponse<List<PostViewModel>> Success(string message, List<PostViewModel> data)
        {
            return new CrawlerGoogleResponse<List<PostViewModel>>
            {
                IsSuccess = true,
                Message = message,
                Data = data
            };
        }
        private CrawlerGoogleResponse<List<PostViewModel>> Fail(string message)
        {
            return new CrawlerGoogleResponse<List<PostViewModel>>
            {
                IsSuccess = false,
                Message = message,
                Data = new List<PostViewModel>()
            };
        }
    }
}