using System.Net.Http.Json;
using Weather.Core.Interfaces.Clients;
using Weather.Core.Models;

namespace Weather.Application.Clients
{
    public class WeatherApiClient : IWeatherApiClient
    {
        private readonly HttpClient _http;

        public WeatherApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<TemperatureResponse> GetAsync(int cityId)
        {
            var response = await _http.GetAsync($"/{cityId}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<TemperatureResponse>() ?? new();
        }

        public async Task<TemperatureResponse> GetFakeAsync(int cityId)
        {
            await Task.Delay(100);


            // FAKE (API not exist)
            if (Random.Shared.Next(0, 9) == 0)
                throw new Exception("Simulated API failure");

            var rnd = new Random();

            return new TemperatureResponse
            {
                TemperatureC = Math.Round((decimal)(rnd.NextDouble() * 30), 2),
                MeasuredAtUtc = DateTime.UtcNow
            };
        }
    }
}
