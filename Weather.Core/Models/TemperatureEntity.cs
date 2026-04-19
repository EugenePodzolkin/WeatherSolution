using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Weather.Core.Models
{
    /// <summary>
    /// Represents a temperature record for a specific city, 
    /// including the temperature in Celsius and the timestamp of when it was measured.
    /// </summary>
    public class TemperatureEntity
    {
        /// <summary>
        /// The city name. This is used as the unique identifier 
        /// for the temperature record in the database.
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        public required string Id { get; set; }

        /// <summary>
        /// The temperature in Celsius for the specified city. 
        /// This value is stored as a decimal to allow for more 
        /// precise temperature readings, including fractional degrees.
        /// </summary>
        public decimal TemperatureC { get; set; }

        /// <summary>
        /// The UTC timestamp indicating when the temperature was measured.
        /// </summary>
        public DateTime MeasuredAtUtc { get; set; }
    }
}
