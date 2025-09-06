using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Microsoft.AspNetCore.Mvc;
using SLMS.API.Services;
using SLMS.Data.DBContext;
using SLMS.Entity.EntityModel;
using Microsoft.EntityFrameworkCore;
using Serilog.Core;

namespace SLMS.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class GmailAuthController : ControllerBase
    {
        private readonly GmailSenderService _gmailService;

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<GmailAuthController> _logger;
        private readonly IWebHostEnvironment _env;

        public GmailAuthController(
       IServiceScopeFactory scopeFactory,
       ILogger<GmailAuthController> logger,
       IWebHostEnvironment env)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _env = env;
        }

        [HttpGet("reauth-url")]
        public async Task<IActionResult> GetReauthUrl()
        {
            // Generate OAuth URL for re-authentication
            var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = GoogleClientSecrets.FromFile("credentials.json").Secrets,
                Scopes = new[] { GmailService.Scope.GmailSend, GmailService.Scope.GmailReadonly }
            });

            var redirectUri = "http://localhost:5279/api/GmailAuth/oauth-callback"; // URI đã đăng ký ở Google
            var authUrl = flow.CreateAuthorizationCodeRequest(redirectUri).Build().ToString();

            return Ok(new { authUrl });
        }


        public class ExchangeCodeRequest
        {
            public string AuthorizationCode { get; set; } = string.Empty;
        }

        [HttpPost("exchange-code")]
        public async Task<IActionResult> ExchangeAuthorizationCode([FromBody] ExchangeCodeRequest request)
        {
            try
            {
                var credFile = Path.Combine(_env.ContentRootPath, "credentials.json");

                if (!System.IO.File.Exists(credFile))
                {
                    return NotFound("credentials.json not found");
                }

                var secrets = GoogleClientSecrets.FromFile(credFile).Secrets;

                var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = secrets,
                    Scopes = new[] {
                    GmailService.Scope.GmailSend,
                    GmailService.Scope.GmailReadonly
                }
                });

                // Exchange authorization code for tokens
                var tokenResponse = await flow.ExchangeCodeForTokenAsync(
                    "user",
                    request.AuthorizationCode,
                    "http://localhost:5279/api/GmailAuth/oauth-callback",
                    CancellationToken.None
                );

                // Save tokens to database
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<SLMSDBContext>();

                // Remove old tokens
                var oldTokens = await dbContext.GmailTokens.ToListAsync();
                if (oldTokens.Any())
                {
                    dbContext.GmailTokens.RemoveRange(oldTokens);
                }

                // Add new token
                var newToken = new GmailToken
                {
                    AccessToken = tokenResponse.AccessToken,
                    RefreshToken = tokenResponse.RefreshToken,
                    TokenType = tokenResponse.TokenType,
                    Email = "slmssg45@gmail.com",
                    ExpiresInSeconds = tokenResponse.ExpiresInSeconds ?? 3600,
                    IssuedUtc = tokenResponse.IssuedUtc
                   
                };

                dbContext.GmailTokens.Add(newToken);
                await dbContext.SaveChangesAsync();

                _logger.LogInformation("✅ New Gmail tokens saved to database successfully");

                return Ok(new
                {
                    message = "✅ Tokens đã được lưu thành công! Gmail service sẽ hoạt động bình thường.",
                    tokenInfo = new
                    {
                        email = newToken.Email,
                        issuedAt = newToken.IssuedUtc,
                        expiresIn = newToken.ExpiresInSeconds
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exchanging authorization code");
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("token-status")]
        public async Task<IActionResult> GetTokenStatus()
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<SLMSDBContext>();

                var token = await dbContext.GmailTokens.FirstOrDefaultAsync();

                if (token == null)
                {
                    return Ok(new
                    {
                        status = "NO_TOKEN",
                        message = "Không có token nào trong database"
                    });
                }

                var isExpired = token.IssuedUtc.AddSeconds(token.ExpiresInSeconds) < DateTime.UtcNow;

                return Ok(new
                {
                    status = isExpired ? "EXPIRED" : "VALID",
                    email = token.Email,
                    issuedAt = token.IssuedUtc,
                    expiresAt = token.IssuedUtc.AddSeconds(token.ExpiresInSeconds),
                    isExpired = isExpired
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking token status");
                return BadRequest($"Error: {ex.Message}");
            }
        }

        [HttpGet("oauth-callback")]
        public async Task<IActionResult> OAuthCallback([FromQuery] string code, [FromQuery] string scope)
        {
            if (string.IsNullOrEmpty(code))
                return BadRequest("Missing auth code");

            // Gọi lại exchange-code ở đây hoặc reuse code trong DB
            return Ok(new { message = "Authorization code received", code, scope });
        }
    }
}
