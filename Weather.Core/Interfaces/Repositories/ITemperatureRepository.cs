using Weather.Core.Models;

namespace Weather.Core.Interfaces.Repositories
{
    /// <summary>
    /// Repository interface for managing temperature data. 
    /// Provides methods to retrieve and update temperature information for cities.
    /// </summary>
    public interface ITemperatureRepository
    {
        /// <summary>
        /// Asynchronously retrieves the temperature data for a specified city.
        /// </summary>
        /// <param name="city"></param>
        /// <returns></returns>
        Task<TemperatureEntity?> GetAsync(string city);


        /// <summary>
        /// Asynchronously inserts or updates the temperature data for a city. 
        /// If the city already exists, its temperature data will be updated; 
        /// otherwise, a new entry will be created.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task UpsertAsync(TemperatureEntity data);
    }
}
