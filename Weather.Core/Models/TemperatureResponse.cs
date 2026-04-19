
namespace Weather.Core.Models
{
    /// <summary>
    /// Represents the response model for temperature data
    /// </summary>
    public class TemperatureResponse
    {
        /// <summary>
        /// The temperature in Celsius. This value is returned as part of the response
        /// </summary>
        public decimal TemperatureC { get; set; }

        /// <summary>
        /// The UTC timestamp indicating when the temperature was measured. 
        /// This is included in the response to provide context on the freshness of the temperature data.
        /// </summary>
        public DateTime MeasuredAtUtc { get; set; }
    }
}
