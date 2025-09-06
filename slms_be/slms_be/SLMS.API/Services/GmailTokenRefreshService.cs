//using Google.Apis.Auth.OAuth2;
//using Google.Apis.Auth.OAuth2.Flows;
//using Google.Apis.Util;
//using Google.Apis.Util.Store;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System;
//using System.IO;
//using System.Threading;
//using System.Threading.Tasks;

//public interface IGmailTokenRefreshService
//{
//    Task<UserCredential> GetCredentialAsync(CancellationToken cancellationToken = default);
//}

//public class GmailTokenRefreshService : IGmailTokenRefreshService
//{
//    private readonly SLMS.Data.DBContext.SLMSDBContext _dbContext;
//    private readonly ILogger<GmailTokenRefreshService> _logger;
//    private readonly string[] _scopes = { "https://www.googleapis.com/auth/gmail.send" };
//    private readonly string _clientSecretFile = "client_secret.json"; // file OAuth 2.0 credentials

//    public GmailTokenRefreshService(SLMS.Data.DBContext.SLMSDBContext dbContext, ILogger<GmailTokenRefreshService> logger)
//    {
//        _dbContext = dbContext;
//        _logger = logger;
//    }

//    public async Task<UserCredential> GetCredentialAsync(CancellationToken cancellationToken = default)
//    {
//        var tokenEntity = await _dbContext.GmailTokens.FirstOrDefaultAsync(cancellationToken);

//        if (tokenEntity == null)
//        {
//            throw new Exception("No Gmail token found in database. Please authenticate first.");
//        }

//        var tokenResponse = new Google.Apis.Auth.OAuth2.Responses.TokenResponse
//        {
//            AccessToken = tokenEntity.AccessToken,
//            RefreshToken = tokenEntity.RefreshToken,
//            TokenType = tokenEntity.TokenType,
//            ExpiresInSeconds = tokenEntity.ExpiresInSeconds,
//            IssuedUtc = tokenEntity.IssuedUtc
//        };

//        var clientSecrets = GoogleClientSecrets.FromFile(_clientSecretFile).Secrets;

//        var credential = new UserCredential(new GoogleAuthorizationCodeFlow(
//            new GoogleAuthorizationCodeFlow.Initializer
//            {
//                ClientSecrets = clientSecrets,
//                Scopes = _scopes,
//                DataStore = new NullDataStore() // Không lưu file local
//            }),
//            "user",
//            tokenResponse
//        );

//        // Kiểm tra & refresh nếu cần
//        if (credential.Token.IsExpired(SystemClock.Default))
//        {
//            _logger.LogInformation("Gmail token expired. Refreshing...");
//            bool success = await credential.RefreshTokenAsync(cancellationToken);

//            if (!success)
//                throw new Exception("Failed to refresh Gmail token.");

//            // Cập nhật DB
//            tokenEntity.AccessToken = credential.Token.AccessToken;
//            tokenEntity.RefreshToken = credential.Token.RefreshToken ?? tokenEntity.RefreshToken;
//            tokenEntity.TokenType = credential.Token.TokenType;
//            tokenEntity.ExpiresInSeconds = credential.Token.ExpiresInSeconds ?? 0;
//            tokenEntity.IssuedUtc = credential.Token.IssuedUtc;

//            _dbContext.GmailTokens.Update(tokenEntity);
//            await _dbContext.SaveChangesAsync(cancellationToken);

//            _logger.LogInformation("Gmail token refreshed and saved to database.");
//        }
//        else
//        {
//            _logger.LogInformation("Gmail token is still valid.");
//        }

//        return credential;
//    }
//}