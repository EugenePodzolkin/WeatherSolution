using MongoDB.Driver;
using Polly;
using Polly.Extensions.Http;
using Weather.Core.Interfaces.Clients;
using Weather.Core.Interfaces.Repositories;
using Weather.Infrastructure.Clients;
using Weather.Infrastructure.Repositories;
using Weather.Processing.Services;

namespace Weather.Processing
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            // Worker
            builder.Services.AddHostedService<WeatherProcessingService>();

            // Services
            builder.Services.AddScoped<IWeatherUpdateService, WeatherUpdateService>();

            // Clients
            builder.Services.AddHttpClient<IWeatherApiClient, WeatherApiClient>(c =>
            {
                c.BaseAddress = new Uri("https://nejakepocasie.net");
            });

            // Mongo
            builder.Services.AddSingleton<IMongoClient>(sp =>
            {
                return new MongoClient(builder.Configuration["ConnectionStrings:MongoDb"]);
            });

            // HttpClient with Polly retry policy
            builder.Services.AddHttpClient<IWeatherApiClient, WeatherApiClient>()
                .AddPolicyHandler(HttpPolicyExtensions.HandleTransientHttpError()
                                        .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(retryAttempt)))
                .AddPolicyHandler(HttpPolicyExtensions.HandleTransientHttpError()
                                        .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30)));

            //Repositories
            builder.Services.AddSingleton<ITemperatureRepository, MongoTemperatureRepository>(); 

            var host = builder.Build();
            host.Run();
        }
    }
}