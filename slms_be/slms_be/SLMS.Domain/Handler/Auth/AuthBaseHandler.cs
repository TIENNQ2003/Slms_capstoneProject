using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Training.Data.Infrastructure.Interfaces;
using SLMS.Domain.ViewModel.Users.SignIn;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SLMS.Domain.Handler.Auth
{
    public class AuthBaseHandler : BaseHandler
    {
        protected readonly IConfiguration _config;

        protected readonly SLMS.Data.DBContext.SLMSDBContext _context;


       

        public AuthBaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContext, IConfiguration config, SLMS.Data.DBContext.SLMSDBContext context)
          : base(unitOfWork, httpContext)
        {
            _config = config;
            _context = context;
        }

        protected string GenerateJwtToken(SLMS.Entity.EntityModel.Users user)
        {
            try
            {

                var role = user.IsAdmin == true ? "Admin" : "User";

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                    new Claim("userId", user.Id.ToString()),
                    new Claim(ClaimTypes.Role, role)
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken(
                    issuer: _config["Jwt:Issuer"],
                    audience: _config["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddDays(1),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected string GenerateSecurePassword(int length)
        {
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string digits = "0123456789";
            const string specials = "!@#$%^&*()-_=+[]{}<>?/";

            var allChars = upper + lower + digits + specials;
            var rand = new Random();
            var password = new StringBuilder();

            password.Append(upper[rand.Next(upper.Length)]);
            password.Append(lower[rand.Next(lower.Length)]);
            password.Append(digits[rand.Next(digits.Length)]);
            password.Append(specials[rand.Next(specials.Length)]);

            for (int i = 4; i < length; i++)
            {
                password.Append(allChars[rand.Next(allChars.Length)]);
            }

            return new string(password.ToString().OrderBy(_ => rand.Next()).ToArray());
        }


        protected async Task<GoogleUserInfo?> GetGoogleUserInfo(string accessToken)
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






    }
}
