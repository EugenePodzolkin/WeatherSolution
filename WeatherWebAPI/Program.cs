
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Polly;
using Polly.Extensions.Http;
using StackExchange.Redis;
using System.Text;
using Weather.Infrastructure.Clients;
using Weather.Infrastructure.Repositories;
using Weather.Core.Interfaces.Clients;
using Weather.Core.Interfaces.Repositories;
using WeatherWebAPI.Services;

namespace WeatherWebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Enter: Bearer {your token}"
                });

                options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            // JWT Authentication setup
            var jwtKey = builder.Configuration["Jwt:Key"];

            if (string.IsNullOrWhiteSpace(jwtKey))
                throw new InvalidOperationException("Jwt:Key is not configured");
            var key = Encoding.UTF8.GetBytes(jwtKey); 

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddAuthorization();


            builder.Services.AddScoped<ITemperatureService, TemperatureService>();
            builder.Services.AddScoped<IWeatherApiClient, WeatherApiClient>();

            /*
            builder.Services.AddHttpClient<IWeatherApiClient, WeatherApiClient>(c =>
            {
                c.BaseAddress = new Uri("https://nejakepocasie.net");
            });
            */


            // MongoDB connection
            builder.Services.AddSingleton<IMongoClient>(new MongoClient(builder.Configuration["ConnectionStrings:MongoDb"]));
            builder.Services.AddScoped<ITemperatureRepository, MongoTemperatureRepository>();

            // HttpClient with Polly retry policy
            builder.Services.AddHttpClient<IWeatherApiClient, WeatherApiClient>()
                .AddPolicyHandler(HttpPolicyExtensions.HandleTransientHttpError()
                                        .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(retryAttempt)))
                .AddPolicyHandler(HttpPolicyExtensions.HandleTransientHttpError()
                                        .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30)));


            var app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
