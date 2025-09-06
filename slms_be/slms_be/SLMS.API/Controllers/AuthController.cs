using Google.Apis.Gmail.v1;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;
using SLMS.Domain.Service.Auth;
using SLMS.Domain.ViewModel.Users;
using SLMS.API.Services;
using SLMS.Entity.EntityModel;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SLMS.Domain.ViewModel.Users.ChangePassword;
using SLMS.Domain.Service.Interface.User;
using SLMS.Domain.ViewModel.Users.Profile;
using static SLMS.Domain.ViewModel.Objects.SecurityObjectId.TikTokUserInfoResponse.UserInfo;
using SLMS.Domain.ViewModel.Users.SignIn;
using System.Net.Http.Headers;
using System.Text.Json;
using SLMS.Domain.Service.Interface.Auth;
using SLMS.Domain.Command.Auth.SignIn;
using SLMS.Domain.Command.Auth.SignUp;
using SLMS.Domain.Command.Auth.ForgotPassword;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace SLMS.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly SLMS.Data.DBContext.SLMSDBContext _context;
        private readonly IConfiguration _config;

        private readonly ICurrentUserService _currentUserService;

        private readonly IAuthService _authService;

        private readonly Cloudinary _cloudinary;


        public AuthController(Cloudinary cloudinary, IAuthService authService, SLMS.Data.DBContext.SLMSDBContext context, IConfiguration config, ICurrentUserService currentUserService)
        {
            _cloudinary = cloudinary;
            _authService = authService;
            _context = context;
            _config = config;
            _currentUserService = currentUserService;
        }


        [AllowAnonymous]
        [HttpPost("sign-in")]

        public async Task<IActionResult> SignIn([FromBody] SignInCommand request)
        {
            var result = await _authService.SignIn(request);

            return Ok(result);
        }

        [Authorize]
        [HttpPost("sign-out")]
        public IActionResult SignOut()
        {
            var userId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { statusCode = 401, message = "Unanthorized" });
            }


            return Ok(new { statusCode = 200, message = "Đăg xuất thành công." });
        }

        private string GenerateJwtToken(SLMS.Entity.EntityModel.Users user)
        {
            try
            {
                var claims = new[]
            {
            new Claim(JwtRegisteredClaimNames.Sub, user.Email),
            new Claim("userId", user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName)
        };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(3),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);

            }
            catch (Exception ex)
            {
                throw ex;
            }


        }


        [HttpPost("sign-up/verify-otp")]

        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpCommand request)
        {
            var result = await _authService.VerifyOtp(request);

            return Ok(result);
        }
        

        //}

        [HttpPost("sign-up/request-otp")]

        public async Task<IActionResult> RequestOtp([FromBody] RequestOtpCommand request)
        {
            var result = await _authService.RequestOtp(request);

            return Ok(result);
        }


        [HttpPost("forgot-password")]

        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand request)
        {
            var result = await _authService.ForgotPassword(request);

            return Ok(result);
        }

     

     

        [Authorize]
        [HttpPatch("change-password")]

        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand request)
        {
            var result = await _authService.ChangePassword(request);
            return Ok(result);
        }
      
        [Authorize]
        [HttpGet("profile")]

        public async Task<IActionResult> GetProfile()
        {
            var result = await _authService.GetProfile(new GetProfileQuery());

            return Ok(result);
        }



        [Authorize]
        [HttpPatch("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileViewModel model)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new { statusCode = 401, message = "Unauthorized" });

                var user = await _context.Users
                            .FirstOrDefaultAsync(u => u.Id.ToString() == userId && u.DeletedDate == null);

                if (userId != user.Id.ToString())
                {
                    return Unauthorized(new
                    {
                        statusCode = 401,
                        message = "Unanthorized"
                    });
                }

                if (user == null)
                    return NotFound(new { statusCode = 401, message = "User not found" });

                // Cập nhật thông tin
                user.FullName = model.FullName?.Trim();

                user.Address = model.Address?.Trim();

                user.ImageUrl = model?.ImageUrl;

                await _context.SaveChangesAsync();

                return Ok(new { statusCode = 200, message = "Cập nhật thông tin thành công." });
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        [AllowAnonymous]
        [HttpPost("sign-in-google")]

        public async Task<IActionResult> SignInWithGoogle([FromBody] SignInWithGoogleCommand request)
        {
            var result = await _authService.SignInWithGoogle(request);
            return Ok(result);
        }

    

        private async Task<GoogleUserInfo?> GetGoogleUserInfo(string accessToken)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await client.GetAsync("https://www.googleapis.com/oauth2/v3/userinfo");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<GoogleUserInfo>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }


        [Authorize]
        [HttpPost("upload-avatar")]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { statusCode = 400, message = "File is required" });

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(ext))
                    return BadRequest(new { statusCode = 400, message = "Invalid file type" });

                var fileName = $"{Guid.NewGuid()}{ext}";
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "avatars");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var avatarUrl = $"/uploads/avatars/{fileName}";

                // Cập nhật ImageUrl vào user
                var userId = _currentUserService.GetUserId();
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id.ToString() == userId && u.DeletedDate == null);

                if (user == null)
                    return Unauthorized(new { statusCode = 401, message = "User not found" });

                user.ImageUrl = avatarUrl;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    statusCode = 200,
                    message = "Upload thành công",
                    imageUrl = avatarUrl
                });
            }
            catch (Exception ex)
            {
                // Ghi log hoặc return lỗi chi tiết
                return StatusCode(500, new
                {
                    statusCode = 500,
                    message = "Đã xảy ra lỗi khi upload ảnh.",
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [AllowAnonymous]
        [HttpPost("upload-cloudinary")]
        public async Task<IActionResult> UploadImage(IFormFile file, [FromQuery] string? oldPublicId)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("No file uploaded.");
                }

                if (!string.IsNullOrEmpty(oldPublicId))
                {
                    await _cloudinary.DeleteResourcesAsync(new DelResParams
                    {
                        PublicIds = new List<string> { oldPublicId },
                        Invalidate = true
                    });
                }

                await using var stream = file.OpenReadStream();

                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                    UseFilename = true,
                    UniqueFilename = true,
                    Overwrite = false,
                    Folder = "slms_uploads" // Tuỳ chọn: tên folder trên Cloudinary
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    return Ok(new
                    {
                        url = uploadResult.SecureUrl.ToString(),
                        publicId = uploadResult.PublicId
                    });
                }

                return StatusCode(500, "Image upload failed.");

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    statusCode = 500,
                    message = "Đã xảy ra lỗi khi upload ảnh.",
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }

        }

    }



}
