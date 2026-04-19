using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weather.Processing.Services;

namespace Weather.Processing
{
    public class WeatherProcessingService : BackgroundService
    {
        //private readonly IWeatherUpdateService _service;

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<WeatherProcessingService> _logger;

        public WeatherProcessingService(
            IServiceScopeFactory scopeFactory,
            ILogger<WeatherProcessingService> logger) 
        {

            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker started");


            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider
                .GetRequiredService<IWeatherUpdateService>();

            //First run immediately
            await service.UpdateAllCities(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {

                var delay = GetDelayUntilNextRun();

                _logger.LogInformation("Next run in {Delay}", delay);

                await Task.Delay(delay, stoppingToken);
                //await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);

                await service.UpdateAllCities(stoppingToken);
                _logger.LogInformation("Update temperature completed");
            }
        }

        private TimeSpan GetDelayUntilNextRun()
        {
            var now = DateTime.UtcNow;

            var next9 = now.Date.AddHours(9).AddMinutes(5);
            var next16 = now.Date.AddHours(16).AddMinutes(5);

            if (now < next9) return next9 - now;
            if (now < next16) return next16 - now;

            return next9.AddDays(1) - now;
        }
    }
}
