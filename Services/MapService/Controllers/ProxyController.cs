using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http;

namespace MapService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProxyController : ControllerBase
    {
        private static readonly CookieContainer _cookieContainer = new CookieContainer();
        private static readonly HttpClientHandler _handler = new HttpClientHandler
        {
            CookieContainer = _cookieContainer,
            UseCookies = true,
            AllowAutoRedirect = true
        };

        private static readonly HttpClient _client = new HttpClient(_handler);

        private const string BaseUrl = "https://giaothong.hochiminhcity.gov.vn";

        public ProxyController()
        {
            if (_cookieContainer.Count == 0)
            {
                InitSession().GetAwaiter().GetResult();
            }
        }

        /// <summary>
        /// Tạo session bằng cách load map.aspx
        /// </summary>
        private static async Task InitSession()
        {
            var initUrl = $"{BaseUrl}/map.aspx";

            var request = new HttpRequestMessage(HttpMethod.Get, initUrl);
            request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) " +
                                               "AppleWebKit/537.36 (KHTML, like Gecko) " +
                                               "Chrome/122.0.0.0 Safari/537.36");

            var response = await _client.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        /// <summary>
        /// Proxy gọi camera, đảm bảo session có cookie hợp lệ
        /// </summary>
        [HttpGet("camera")]
        public async Task<IActionResult> GetCamera([FromQuery] string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Thiếu id camera");

            var camUrl = $"{BaseUrl}:8007/Render/CameraHandler.ashx?id={id}";

            var camRequest = new HttpRequestMessage(HttpMethod.Get, camUrl);
            camRequest.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) " +
                                                  "AppleWebKit/537.36 (KHTML, like Gecko) " +
                                                  "Chrome/122.0.0.0 Safari/537.36");
            camRequest.Headers.Referrer = new Uri($"{BaseUrl}/map.aspx");

            var camResponse = await _client.SendAsync(camRequest);

            if (!camResponse.IsSuccessStatusCode)
            {
                await InitSession();
                camResponse = await _client.SendAsync(camRequest);
            }

            if (!camResponse.IsSuccessStatusCode)
            {
                return StatusCode((int)camResponse.StatusCode, "Không lấy được camera");
            }

            var bytes = await camResponse.Content.ReadAsByteArrayAsync();
            return File(bytes, "image/jpeg");
        }
    }
}
