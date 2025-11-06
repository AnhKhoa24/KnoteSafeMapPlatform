
namespace UserService.Common.Services;

using UserService.Contracts;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text;

public class GeoService
{
   private readonly HttpClient _httpClient;
   private readonly string _getDistrictUrl;

   public GeoService(HttpClient httpClient, IOptions<GeoApiSettings> options)
   {
      _httpClient = httpClient;
      _getDistrictUrl = options.Value.GetDistrictUrl;
   }

   public async Task<DistrictResponse?> GetDistrictAsync(double lat, double lon)
   {
      var payload = new LocationRequest(lat, lon);
      var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
      {
         PropertyNamingPolicy = JsonNamingPolicy.CamelCase
      });

      var content = new StringContent(json, Encoding.UTF8, "application/json");

      var response = await _httpClient.PostAsync(_getDistrictUrl, content);
      if (!response.IsSuccessStatusCode) return null;

      var stream = await response.Content.ReadAsStreamAsync();
      return await JsonSerializer.DeserializeAsync<DistrictResponse>(stream,
          new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
   }
}

