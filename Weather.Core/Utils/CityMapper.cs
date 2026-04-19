using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weather.Core.Utils
{
    /// <summary>
    /// Utility class for mapping city names to their corresponding IDs. 
    /// This is used to convert user-friendly city names into a format that 
    /// can be easily processed by the Weather API client.
    /// </summary>
    public static class CityMapper
    {
        /// <summary>
        /// Converts a city name to its corresponding ID. 
        /// The mapping is case-insensitive and supports the following cities:
        /// </summary>
        /// <param name="city"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static int ToId(string city) => city.ToLower() switch
        {
            "bratislava" => 1,
            "praha" => 2,
            "budapest" => 3,
            "vieden" => 4,
            _ => throw new ArgumentException($"Unsupported city: {city}")
        };
    }
}
