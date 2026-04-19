using Weather.Core.Interfaces.Clients;
using Weather.Core.Interfaces.Repositories;
using Weather.Core.Models;
using Weather.Core.Utils;

namespace WeatherWebAPI.Services
{
    public class TemperatureService : ITemperatureService
    {
        private readonly IWeatherApiClient _weatherApiClient;
        private readonly ILogger<TemperatureService> _logger;
        private readonly ITemperatureRepository _repo;

        public TemperatureService(
            IWeatherApiClient weatherApiClient, 
            ITemperatureRepository repo, 
            ILogger<TemperatureService> logger
            )
        {
            _weatherApiClient = weatherApiClient;
            _repo = repo;
            _logger = logger;
        }

        public async Task<TemperatureResponse> GetTemperatureAsync(string city)
        {
            try
            {
                var data = await _repo.GetAsync(city);

                if (data == null)
                {
                    _logger.LogWarning($"Temperature data not exist in DB.");

                    var temperatureData = await _weatherApiClient.GetFakeAsync(CityMapper.ToId(city));
                    temperatureData.TemperatureC = Math.Round(temperatureData.TemperatureC, 2);

                    _logger.LogInformation($"Temperature data is obtained from external WeatherAPI.");

                    return temperatureData;
                }

                return new TemperatureResponse
                {
                    TemperatureC = data.TemperatureC,
                    MeasuredAtUtc = data.MeasuredAtUtc
                };
            }
            catch (Exception ex)
            { 
                _logger.LogError(ex, $"Failed to retrieve data.");
                throw new ApplicationException("Failed to retrieve data. Please try again later.", ex);
            }
        }
    }
}
