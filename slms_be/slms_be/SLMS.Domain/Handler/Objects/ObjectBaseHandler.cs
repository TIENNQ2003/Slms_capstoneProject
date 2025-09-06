using Microsoft.AspNetCore.Http;
using OpenQA.Selenium;
using SLMS.Entity.EntityModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Training.Data.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using SLMS.Domain.ViewModel.CrawlerTiktok;
using static Microsoft.IO.RecyclableMemoryStreamManager;
using System.Threading;
using System.Text.Json;
using SLMS.Domain.ViewModel.Objects.SecurityObjectId;
using Microsoft.EntityFrameworkCore;
using SLMS.Domain.Helper.Encryption;
using SLMS.Domain.Helper.ApiKey;

namespace SLMS.Domain.Handler.Objects
{
    public class ObjectBaseHandler : BaseHandler
    {
        protected readonly TiktokApiSettings _tiktokApiSettings;
        protected readonly ApiKeyApiSettings _apiKeyApiSettings;
        protected readonly HttpClient _httpClient;
        protected ObjectBaseHandler(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        protected ObjectBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<ApiKeyApiSettings> apiKeyApiSettings, IOptions<TiktokApiSettings> tiktokApiSettings, HttpClient httpClient) : base(unitOfWork, httpContext)
        {
            _tiktokApiSettings = tiktokApiSettings.Value;
            _apiKeyApiSettings = apiKeyApiSettings.Value;
            _httpClient = httpClient;
        }

        protected ObjectBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IOptions<TiktokApiSettings> tiktokApiSettings, HttpClient httpClient) : base(unitOfWork, httpContext)
        {
            _tiktokApiSettings = tiktokApiSettings.Value;
            _httpClient = httpClient;
        }
        protected string Key => _apiKeyApiSettings.Key;
        protected string IV => _apiKeyApiSettings.IV;
        protected string HostForSearch => _tiktokApiSettings.HostForSearch;
        protected string RapidApiKey => _tiktokApiSettings.Key;

        public async Task<SLMS.Entity.EntityModel.ApiKeys?> GetAvailableTiktokApiKeyAsync()
        {
            var availableKey = await _unitOfWork.ApiKey.GetQueryable()
                .Where(x => x.Status != ApikeyStatus.Exceeded
                    && x.Note.Equals("Tiktok scraper")
                    && (x.ExpiresAt == null || x.ExpiresAt > DateTime.Now))
                .FirstOrDefaultAsync();

            if (availableKey != null)
            {
                //availableKey.ApiKey = EncryptionHelper.Decrypt(availableKey.ApiKey, Key, IV); // chỉ decrypt
                return availableKey;
            }

            return null;
        }


        protected async Task<bool> CheckObjectExist(string Name, string Url, Entity.EntityModel.Platform platform)
        {
            return await _unitOfWork.Object.CheckExist(x => (x.Url == Url && x.ObjectPlatform == platform && x.CreatedBy.ToString() == GetCurrentUserId() && x.IsActive == true) ||
            (x.Name == Name && x.ObjectPlatform == platform && x.CreatedBy.ToString() == GetCurrentUserId() && x.IsActive == true));
        }

        protected async Task<bool> CheckObjectExistByOriginId(string Name, string originId, Entity.EntityModel.Platform platform)
        {
            return await _unitOfWork.Object.CheckExist(x => (x.OriginId == originId && x.ObjectPlatform == platform && x.CreatedBy.ToString() == GetCurrentUserId()) ||
            (x.Name == Name && x.ObjectPlatform == platform && x.CreatedBy.ToString() == GetCurrentUserId()));
        }

        protected async Task<bool> CheckValidateUrl(string Url, Entity.EntityModel.Platform platform)
        {
            if (platform == Entity.EntityModel.Platform.Facebook)
            {
                if (string.IsNullOrEmpty(Url) || !Url.StartsWith("https://www.facebook.com/"))
                {
                    return false;
                }

            }
            else if (platform == Entity.EntityModel.Platform.Tiktok)
            {
                if (string.IsNullOrEmpty(Url) || !Url.StartsWith("https://www.tiktok.com/@"))
                {
                    return false;
                }
            }
            else if (platform == Entity.EntityModel.Platform.Youtube)
            {
                if (string.IsNullOrEmpty(Url) || !Url.StartsWith("https://www.youtube.com/@") && !Url.StartsWith("https://www.youtube.com/c/"))
                {
                    return false;
                }
            }
            return true;
        }
        protected async Task<bool> CheckObjectExistExceptId(Entity.EntityModel.Platform platform, string url, Guid Id)
        {
            return await _unitOfWork.Object.CheckExist(x => x.Id != Id && (x.ObjectPlatform == platform && x.Url == url));
        }
        protected string ExtractUsername(string url)
        {
            var match = Regex.Match(url, @"tiktok\.com/@([^/?]+)");
            return match.Success ? match.Groups[1].Value : null;
        }
        protected async Task<string> getSecurityObjectId(string url)
        {
            try
            {
                var TiktokApiKey = await GetAvailableTiktokApiKeyAsync();
                if (TiktokApiKey == null)
                {
                    return null;
                }
                var apikey = EncryptionHelper.Decrypt(TiktokApiKey.ApiKey, Key, IV);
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

                var content = await response.Content.ReadAsStringAsync();
                var apiResponse = System.Text.Json.JsonSerializer.Deserialize<TikTokUserInfoResponse>(content, options);

                return apiResponse?.userInfo?.user?.secUid;
            }catch(Exception ex)
            {
                return null;
            }
        }
        protected async Task<bool> CheckObjectExistByID(Guid Id)
        {
            return await _unitOfWork.Object.CheckExist(x => x.Id == Id);
        }
    }
}