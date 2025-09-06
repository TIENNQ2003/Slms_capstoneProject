//using Google.Apis.Auth.OAuth2;
//using Google.Apis.Gmail.v1;
//using Google.Apis.Gmail.v1.Data;
//using Google.Apis.Services;
//using Google.Apis.Util.Store;
//using MimeKit;
//using SLMS.Domain.Service.Interface.Report;
//using SLMS.Domain.Helper.Constant.Email;
//using Google.Apis.Auth.OAuth2.Flows;
//using Google.Apis.Auth.OAuth2.Responses;
//using Google.Apis.Util;
//using Microsoft.EntityFrameworkCore;
//using SLMS.Data.DBContext;
//using SLMS.Entity.EntityModel;

//namespace SLMS.API.Services
//{


//    public class GmailSenderService : IGmailSenderService
//    {
//        private readonly ILogger<GmailSenderService> _logger;

//        //private readonly IGmailTokenRefreshService _gmailTokenRefreshService;

//        private readonly IServiceScopeFactory _scopeFactory;

//        private readonly string _credentialsPath;

//        private readonly string _tokenPath;

//        private GmailService _gmailService;

//        private UserCredential _credential;

//        //private readonly SLMS.Data.DBContext.SLMSDBContext _dbContext;

//        public GmailSenderService(ILogger<GmailSenderService> logger, IServiceScopeFactory scopeFactory)
//        {
//            _logger = logger;
//            _credentialsPath = "credentials.json"; // Path to your credentials file
//            _tokenPath = "token.json"; // Path to store the token
//            //_gmailTokenRefreshService = gmailTokenRefreshService;
//            //_dbContext = dbContext;
//            _scopeFactory = scopeFactory;
//        }

//        private async Task<GmailService> GetGmailServiceAsync()
//        {
//            UserCredential credential;

//            // Load client secrets from credentials.json
//            using (var stream = new FileStream(_credentialsPath, FileMode.Open, FileAccess.Read))
//            {
//                string[] scopes = { GmailService.Scope.GmailSend };

//                credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
//                    GoogleClientSecrets.FromStream(stream).Secrets,
//                    scopes,
//                    "user",
//                    CancellationToken.None,
//                    new FileDataStore(_tokenPath, true));
//            }

//            // Create Gmail API service
//            var service = new GmailService(new BaseClientService.Initializer()
//            {
//                HttpClientInitializer = credential,
//                ApplicationName = "SLMS Report Sender",
//            });

//            return service;
//        }

//        private async Task ReAuthenticateAsync()
//        {
//            try
//            {
//                // Xóa token cũ
//                if (Directory.Exists(_tokenPath))
//                {
//                    Directory.Delete(_tokenPath, true);
//                    _logger.LogInformation("🔄 Deleted old token directory");
//                }

//                // Force re-authentication
//                await GetGmailServiceAsync();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Failed to re-authenticate");
//                throw;
//            }
//        }



//        public async Task InitTokenAsync()
//        {
//            string[] Scopes = { GmailService.Scope.GmailSend, GmailService.Scope.GmailReadonly };
//            var credPath = Path.Combine(Directory.GetCurrentDirectory(), "credentials.json");

//            using var stream = new FileStream(credPath, FileMode.Open, FileAccess.Read);
//            var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
//                GoogleClientSecrets.FromStream(stream).Secrets,
//                Scopes,
//                "user",
//                CancellationToken.None,
//                new FileDataStore("token", true)
//            );

//            // Lưu vào DB
//            using var scope = _scopeFactory.CreateScope();
//            var db = scope.ServiceProvider.GetRequiredService<SLMSDBContext>();

//            var tokenEntity = new GmailToken
//            {
//                AccessToken = credential.Token.AccessToken,
//                RefreshToken = credential.Token.RefreshToken,
//                TokenType = credential.Token.TokenType,
//                ExpiresInSeconds = credential.Token.ExpiresInSeconds ?? 0,
//                IssuedUtc = credential.Token.IssuedUtc
//            };

//            db.GmailTokens.Add(tokenEntity);
//            await db.SaveChangesAsync();
//        }

//        public async Task InitializeAsync(IWebHostEnvironment env)
//        {
//                    string[] Scopes = {
//                GmailService.Scope.GmailSend,
//                GmailService.Scope.GmailReadonly
//    };

//            try
//            {
//                //await InitTokenAsync();

//                using var scope = _scopeFactory.CreateScope();
//                var dbContext = scope.ServiceProvider.GetRequiredService<SLMSDBContext>();


//                GmailToken? tokenEntity = null;
//                try
//                {
//                    tokenEntity = await dbContext.GmailTokens.FirstOrDefaultAsync();
//                }
//                catch (Exception dbEx)
//                {
//                    _logger.LogWarning(dbEx, "⚠️ Không thể kết nối DB để lấy Gmail token. Bỏ qua Gmail init.");
//                    return; // Không throw, chỉ bỏ qua Gmail service
//                }

//                if (tokenEntity == null)
//                {
//                    _logger.LogWarning("⚠️ Không tìm thấy Gmail token trong DB. Bỏ qua Gmail init.");
//                    return;
//                }


//                // Lấy credentials.json
//                var credFile =  Path.Combine(env.ContentRootPath, "credentials.json");

//                //if (!File.Exists(credFile))
//                //    throw new FileNotFoundException($"❌ Không tìm thấy file credentials.json tại {credFile}");

//                if (!File.Exists(credFile))
//                {
//                    _logger.LogWarning("⚠️ Không tìm thấy credentials.json. Bỏ qua Gmail init.");
//                    return;
//                }


//                var secrets = GoogleClientSecrets.FromFile(credFile).Secrets;

//                // Tạo credential từ token trong DB
//                var tokenResponse = new TokenResponse
//                {
//                    AccessToken = tokenEntity.AccessToken,
//                    RefreshToken = tokenEntity.RefreshToken,
//                    TokenType = tokenEntity.TokenType,

//                    ExpiresInSeconds = tokenEntity.ExpiresInSeconds,
//                    IssuedUtc = tokenEntity.IssuedUtc
//                };

//                _credential = new UserCredential(
//                    new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
//                    {
//                        ClientSecrets = secrets,
//                        Scopes = Scopes,
//                        DataStore = new NullDataStore()
//                    }),
//                    "user",
//                    tokenResponse
//                );

//                // Refresh token nếu hết hạn
//                if (_credential.Token.IsExpired(SystemClock.Default))
//                {
//                    _logger.LogWarning("⚠️ Token hết hạn. Đang refresh...");



//                    if (!await _credential.RefreshTokenAsync(CancellationToken.None))
//                    {
//                        _logger.LogError("❌ Refresh token invalid hoặc đã bị revoke. Cần cấp quyền lại cho Gmail.");

//                        return;
//                    }

//                    // Cập nhật token mới vào DB
//                    tokenEntity.AccessToken = _credential.Token.AccessToken;
//                    tokenEntity.RefreshToken = _credential.Token.RefreshToken ?? tokenEntity.RefreshToken;
//                    tokenEntity.TokenType = _credential.Token.TokenType;
//                    tokenEntity.Email = "slmssg45@gmail.com";
//                    tokenEntity.ExpiresInSeconds = _credential.Token.ExpiresInSeconds ?? 0;
//                    tokenEntity.IssuedUtc = _credential.Token.IssuedUtc;

//                    dbContext.GmailTokens.Update(tokenEntity);
//                    await dbContext.SaveChangesAsync();

//                    _logger.LogInformation("✅ Token đã được refresh và lưu vào database.");
//                }
//                else
//                {
//                    _logger.LogInformation("✅ Token vẫn còn hiệu lực.");
//                }

//                // Khởi tạo GmailService
//                _gmailService = new GmailService(new BaseClientService.Initializer
//                {
//                    HttpClientInitializer = _credential,
//                    ApplicationName = "Social_Listening_System"
//                });

//                _logger.LogInformation("✅ Gmail service initialized successfully.");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "❌ Failed to initialize Gmail service");
//                //throw;
//            }
//        }




//        public async Task SendEmailAsync(string to, string subject, string body)
//        {
//            // Compose email with MimeKit
//            var emailMessage = new MimeMessage();
//            emailMessage.From.Add(new MailboxAddress("Social Listening System", "slmssg45@gmail.com")); // Change your email
//            emailMessage.To.Add(MailboxAddress.Parse(to));
//            emailMessage.Subject = subject;
//            emailMessage.Body = new TextPart("plain") { Text = body };

//            // Convert email to Base64
//            using var memoryStream = new MemoryStream();
//            await emailMessage.WriteToAsync(memoryStream);

//            var rawMessage = Convert.ToBase64String(memoryStream.ToArray())
//                .Replace("+", "-")
//                .Replace("/", "_")
//                .Replace("=", "");

//            // Send via Gmail API
//            var gmailMessage = new Message { Raw = rawMessage };

//            await _gmailService.Users.Messages.Send(gmailMessage, "me").ExecuteAsync();
//        }

//        public async Task SendEmailHtmlAsync(string to, string subject, string body)
//        {
//            var emailMessage = new MimeMessage();
//            emailMessage.From.Add(new MailboxAddress("Social Listening System", "slmssg45@gmail.com"));
//            emailMessage.To.Add(MailboxAddress.Parse(to));
//            emailMessage.Subject = subject;
//            emailMessage.Body = new TextPart("html") { Text = body };


//            using var memoryStream = new MemoryStream();
//            await emailMessage.WriteToAsync(memoryStream);

//            var rawMessage = Convert.ToBase64String(memoryStream.ToArray())
//                .Replace("+", "-")
//                .Replace("/", "_")
//                .Replace("=", "");

//            var gmailMessage = new Message { Raw = rawMessage };

//            await _gmailService.Users.Messages.Send(gmailMessage, "me").ExecuteAsync();
//        }


//        //public async Task SendReportAsync(string to, string type, byte[] pdfBytes)
//        //{

//        //    try
//        //    {
//        //        var service = await GetGmailServiceAsync();
//        //        // Logic gửi email của bạn ở đây...
//        //        var subject = type switch
//        //        {
//        //            "daily" => "[SLMS] Báo cáo hàng ngày",
//        //            "weekly" => "[SLMS] Báo cáo hàng tuần",
//        //            _ => "[SLMS] Báo cáo định kỳ"
//        //        };

//        //        string body = await GetHtmlFromStorageAsync(to, type); // Placeholder

//        //        var message = new MimeMessage();
//        //        message.From.Add(new MailboxAddress("SLMS", "slmssg45@gmail.com"));
//        //        message.To.Add(MailboxAddress.Parse(to));
//        //        //message.Subject = subject;

//        //        //message.Subject = Encoding.UTF8;
//        //        message.Subject = subject;


//        //        var builder = new BodyBuilder
//        //        {
//        //            HtmlBody = body
//        //        };

//        //        builder.Attachments.Add("SLMS_Báo_cáo_thống_kê.pdf", pdfBytes, new ContentType("application", "pdf"));

//        //        message.Body = builder.ToMessageBody();

//        //        using var ms = new MemoryStream();
//        //        await message.WriteToAsync(ms);
//        //        var raw = Convert.ToBase64String(ms.ToArray())
//        //     .Replace("+", "-")
//        //     .Replace("/", "_")
//        //     .Replace("=", "");

//        //        var gmailMessage = new Message { Raw = raw };

//        //        await _gmailService.Users.Messages.Send(gmailMessage, "me").ExecuteAsync();

//        //        _logger.LogInformation($"✅ Email sent successfully to {to}");
//        //    }
//        //    catch (Google.Apis.Auth.OAuth2.Responses.TokenResponseException ex)
//        //    {
//        //        _logger.LogError(ex, $"❌ Token error when sending email to {to}. Need to re-authenticate.");

//        //        // Xóa token cũ và thử authenticate lại
//        //        await ReAuthenticateAsync();

//        //        // Thử gửi lại
//        //        var service = await GetGmailServiceAsync();
//        //        // Logic gửi email của bạn ở đây...
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        _logger.LogError(ex, $"❌ Failed to send email to {to}");
//        //        throw;
//        //    }


//        //}

//        public async Task SendReportAsync(string to, string type, byte[] pdfBytes)
//        {
//            try
//            {
//                var service = await GetGmailServiceAsync();

//                // Tạo subject với encoding UTF-8
//                var subject = type switch
//                {
//                    "daily" => "[SLMS] Báo cáo hàng ngày",
//                    "weekly" => "[SLMS] Báo cáo hàng tuần",
//                    _ => "[SLMS] Báo cáo định kỳ"
//                };

//                string body = await GetHtmlFromStorageAsync(to, type);

//                var message = new MimeMessage();
//                message.From.Add(new MailboxAddress("SLMS", "slmssg45@gmail.com"));
//                message.To.Add(MailboxAddress.Parse(to));
//                message.Subject = subject;

//                var builder = new BodyBuilder
//                {
//                    HtmlBody = body
//                };

//                // Tạo tên file tiếng Việt với encoding UTF-8
//                string vietnameseFileName = type switch
//                {
//                    "daily" => "SLMS_Báo_cáo_hàng_ngày.pdf",
//                    "weekly" => "SLMS_Báo_cáo_hàng_tuần.pdf",
//                    _ => "SLMS_Báo_cáo_thống_kê.pdf"
//                };

//                // Sử dụng RFC 2047 encoding cho tên file tiếng Việt
//                var encodedFileName = System.Text.Encoding.UTF8.GetBytes(vietnameseFileName);
//                var base64FileName = Convert.ToBase64String(encodedFileName);
//                var rfc2047FileName = $"=?UTF-8?B?{base64FileName}?=";

//                // Thêm attachment với tên file đã encode
//                var attachment = new MimePart("application", "pdf")
//                {
//                    Content = new MimeContent(new MemoryStream(pdfBytes)),
//                    ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
//                    ContentTransferEncoding = ContentEncoding.Base64,
//                    FileName = vietnameseFileName // MimeKit sẽ tự động handle UTF-8
//                };

//                builder.Attachments.Add(attachment);

//                // Hoặc cách đơn giản hơn (MimeKit tự động handle UTF-8):
//                // builder.Attachments.Add(vietnameseFileName, pdfBytes, new ContentType("application", "pdf"));

//                message.Body = builder.ToMessageBody();

//                using var ms = new MemoryStream();
//                await message.WriteToAsync(ms);
//                var raw = Convert.ToBase64String(ms.ToArray())
//                    .Replace("+", "-")
//                    .Replace("/", "_")
//                    .Replace("=", "");

//                var gmailMessage = new Message { Raw = raw };
//                await _gmailService.Users.Messages.Send(gmailMessage, "me").ExecuteAsync();

//                _logger.LogInformation($"✅ Email sent successfully to {to}");
//            }
//            catch (Google.Apis.Auth.OAuth2.Responses.TokenResponseException ex)
//            {
//                _logger.LogError(ex, $"❌ Token error when sending email to {to}. Need to re-authenticate.");
//                await ReAuthenticateAsync();

//                // Retry sending email
//                await SendReportAsync(to, type, pdfBytes);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"❌ Failed to send email to {to}");
//                throw;
//            }
//        }

//        private async Task<string> GetHtmlFromStorageAsync(string to, string type)
//        {
//            // TODO: Lấy nội dung HTML dựng từ frontend gửi lên (ví dụ lưu vào DB hoặc blob storage)
//            return "<h1>Chào bạn, đây là báo cáo " + type + "</h1><p>Chi tiết báo cáo sẽ được bổ sung sau.</p>";
//        }

//        public async Task SendNegativeSentimentEmailAsync(dynamic alertData, string userEmail, string fullName) {
//            var displayName = string.IsNullOrWhiteSpace(fullName) ? "bạn" : fullName;

//            try {
//                string subject = string.Format(EmailTemplates.NegativeSentimentSubject, alertData.TopicName);

//                string systemLink = "http://localhost:5173/posts";
//                string body = string.Format(
//                    EmailTemplates.NegativeSentimentBody,
//                    displayName,
//                    alertData.TopicName,
//                    DateTime.Now,
//                    alertData.NegativePostCount,
//                    systemLink
//                );

//                await SendEmailHtmlAsync(userEmail, subject, body);
//                _logger.LogInformation($"✅ Negative sentiment alert email sent successfully to {userEmail}");
//            }
//            catch (Exception ex) {
//                _logger.LogError(ex, $"❌ Failed to send negative sentiment alert email to {userEmail}");
//                throw;
//            }
//        }
//    }
//}

using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using SLMS.Domain.Service.Interface.Report;
using SLMS.Domain.ViewModel.Email;

namespace SLMS.API.Services
{
    public class GmailSenderService : IGmailSenderService
    {
        private readonly ILogger<GmailSenderService> _logger;
        private readonly string _email = "slmssg45@gmail.com";
        private readonly string _appPassword = "lxxb kydf mgno svnd"; // App Password
        private readonly SystemSettings _systemSettings;

        public GmailSenderService(ILogger<GmailSenderService> logger, IOptions<SystemSettings> systemSettings)
        {
            _logger = logger;
            _systemSettings = systemSettings.Value;
        }

        private async Task SendAsync(MimeMessage message)
        {
            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_email, _appPassword);

                await client.SendAsync(message);
                _logger.LogInformation("✅ Email sent successfully to {to}", message.To.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to send email via SMTP");
                throw;
            }
            finally
            {
                await client.DisconnectAsync(true);
            }
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Social Listening System", _email));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            await SendAsync(message);
        }

        public async Task SendEmailHtmlAsync(string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Social Listening System", _email));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;
            message.Body = new TextPart("html") { Text = body };

            await SendAsync(message);
        }

        public async Task SendReportAsync(string to, string type, byte[] pdfBytes)
        {
            var subject = type switch
            {
                "daily" => "[SLMS] Báo cáo hàng ngày",
                "weekly" => "[SLMS] Báo cáo hàng tuần",
                _ => "[SLMS] Báo cáo định kỳ"
            };

            var body = "<p>Xin chào, vui lòng xem báo cáo trong file đính kèm.</p>";

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("SLMS", _email));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body };
            string fileName = type switch
            {
                "daily" => "SLMS_Bao_cao_hang_ngay.pdf",
                "weekly" => "SLMS_Bao_cao_hang_tuan.pdf",
                _ => "SLMS_Bao_cao_thong_ke.pdf"
            };

            builder.Attachments.Add(fileName, pdfBytes, new ContentType("application", "pdf"));
            message.Body = builder.ToMessageBody();

            await SendAsync(message);
        }

        public async Task SendNegativeSentimentEmailAsync(dynamic alertData, string userEmail, string fullName)
        {
            var displayName = string.IsNullOrWhiteSpace(fullName) ? "bạn" : fullName;

            string subject = $"[SLMS] Cảnh báo tiêu cực về {alertData.TopicName}";
            string systemLink = $"{_systemSettings.SystemLink}/posts";
            string body = string.Format(
                            Domain.Helper.Constant.Email.EmailTemplates.NegativeSentimentBody,
                                displayName,
                                alertData.TopicName,
                                DateTime.Now,
                                alertData.NegativePostCount,
                                systemLink
                            );

            await SendEmailHtmlAsync(userEmail, subject, body);
        }
    }
}
