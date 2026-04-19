using Weather.Core.Models;

namespace WeatherWebAPI.Services
{
    public interface ITemperatureService
    {
        Task<TemperatureResponse> GetTemperatureAsync(string city);
    }
}
