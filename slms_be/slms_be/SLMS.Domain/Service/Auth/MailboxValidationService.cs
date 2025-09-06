using Microsoft.Extensions.Configuration;
using SLMS.Domain.ViewModel.Users.SignUp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SLMS.Domain.Service.Auth
{
    public class MailboxValidationService
    {
        private readonly HttpClient _httpClient;

        private readonly IConfiguration _configuration;

        public MailboxValidationService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<bool> IsEmailValidAsync(string email)
        {
            var apiKey = _configuration["MailboxLayer:ApiKey"];
            var url = $"http://apilayer.net/api/check?access_key={apiKey}&email={email}&smtp=1&format=1";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return false;

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<MailboxLayerResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return result.FormatValid && result.SmtpCheck;
        }

    }
}
