using Weather.Core.Interfaces.Clients;
using Weather.Core.Interfaces.Repositories;
using Weather.Core.Models;
using Weather.Core.Utils;

namespace Weather.Processing.Services
{
    public class WeatherUpdateService : IWeatherUpdateService
    {
        private readonly IWeatherApiClient _api;
        private readonly ITemperatureRepository _repo;
        private readonly ILogger<WeatherUpdateService> _logger;

        public WeatherUpdateService(
            IWeatherApiClient api,
            ITemperatureRepository repo,
            ILogger<WeatherUpdateService> logger)
        {
            _api = api;
            _repo = repo;
            _logger = logger;
        }

        public async Task UpdateAllCities(CancellationToken token)
        {
            var cities = new[] { "bratislava", "praha", "budapest", "vieden" };

            foreach (var city in cities)
            {
                try
                {
                    var id = CityMapper.ToId(city);

                    var data = await _api.GetFakeAsync(id);

                    await _repo.UpsertAsync(new TemperatureEntity
                    {
                        Id = city,
                        TemperatureC = data.TemperatureC,
                        MeasuredAtUtc = data.MeasuredAtUtc
                    });

                    _logger.LogInformation("Updated {City}", city);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed {City}. {Message}", city, ex.Message);
                }
            }
        }
    }
}
