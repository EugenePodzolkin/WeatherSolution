using System.Net.Http.Json;
using Weather.Core.Interfaces.Clients;
using Weather.Core.Models;

namespace Weather.Infrastructure.Clients
{
    /// <summary>
    /// Implementation of the IWeatherApiClient interface for fetching weather data from an external API.
    /// </summary>
    public class WeatherApiClient : IWeatherApiClient
    {
        private readonly HttpClient _http;

        public WeatherApiClient(HttpClient http)
        {
            _http = http;
        }


        /// <inheritdoc />
        public async Task<TemperatureResponse> GetAsync(int cityId)
        {
            try
            {
                var response = await _http.GetAsync($"/{cityId}");
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<TemperatureResponse>() ?? new();
            }
            catch (Exception ex)
            { 
                throw new Exception($"Failed to get temperature for city ID {cityId}: {ex.Message}", ex);
            }

        }


        /// <inheritdoc />
        public async Task<TemperatureResponse> GetFakeAsync(int cityId)
        {
            await Task.Delay(100);

            // FAKE (API not exist)
            if (Random.Shared.Next(0, 20) == 0)
                throw new HttpRequestException("Simulated API failure");

            var rnd = new Random();

            return new TemperatureResponse
            {
                TemperatureC = Math.Round((decimal)(rnd.NextDouble() * 30), 2),
                MeasuredAtUtc = DateTime.UtcNow
            };
        }
    }
}
