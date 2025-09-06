using Microsoft.AspNetCore.Mvc;

namespace SLMS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TiktokController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TiktokController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Resolve short TikTok URL (vd: https://vt.tiktok.com/xxxx) thành link gốc
        /// </summary>
        [HttpGet("resolve-url")]
        public async Task<IActionResult> ResolveUrl([FromQuery] string shortUrl)
        {
            if (string.IsNullOrEmpty(shortUrl))
                return BadRequest("Short URL is required");

            try
            {
                var client = _httpClientFactory.CreateClient();

                // Cho phép theo dõi redirect
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

                // Gửi request nhưng KHÔNG tự động follow redirect
                var handler = new HttpClientHandler { AllowAutoRedirect = false };
                using var customClient = new HttpClient(handler);

                var response = await customClient.GetAsync(shortUrl);

                if ((int)response.StatusCode >= 300 && (int)response.StatusCode < 400)
                {
                    var redirectUrl = response.Headers.Location?.ToString();
                    if (!string.IsNullOrEmpty(redirectUrl))
                    {
                        return Ok(new { resolvedUrl = redirectUrl });
                    }
                }

                return BadRequest("Không resolve được short URL TikTok.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
