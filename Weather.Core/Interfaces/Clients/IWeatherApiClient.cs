using Weather.Core.Models;

namespace Weather.Core.Interfaces.Clients
{
    /// <summary>
    /// Client for fetching weather data from external API.
    /// </summary>
    public interface IWeatherApiClient
    {
        /// <summary>
        /// Fetches the current temperature for a given city ID from the external weather API.
        /// </summary>
        /// <param name="cityId"></param>
        /// <returns></returns>
        Task<TemperatureResponse> GetAsync(int cityId);


        /// <summary>
        /// Fetches a fake temperature response for testing purposes. 
        /// This method simulates the behavior of the real API client without making actual HTTP calls.
        /// </summary>
        /// <param name="cityId"></param>
        /// <returns></returns>
        Task<TemperatureResponse> GetFakeAsync(int cityId);
    }
}
