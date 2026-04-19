using MongoDB.Driver;
using Weather.Core.Interfaces.Repositories;
using Weather.Core.Models;

namespace Weather.Infrastructure.Repositories
{
    /// <summary>
    /// MongoDB implementation of the ITemperatureRepository interface.
    /// </summary>
    public class MongoTemperatureRepository : ITemperatureRepository
    {
        private readonly IMongoCollection<TemperatureEntity> _collection;

        public MongoTemperatureRepository(IMongoClient client)
        {
            var db = client.GetDatabase("weather");
            _collection = db.GetCollection<TemperatureEntity>("temperature");
        }

        /// <summary>
        /// Retrieves the temperature data for a given city. 
        /// Returns null if no data is found.
        /// </summary>
        /// <param name="city"></param>
        /// <returns></returns>
        public async Task<TemperatureEntity?> GetAsync(string city)
        {
            return await _collection
                .Find(x => x.Id == city)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Inserts or updates the temperature data for a city. 
        /// If a record with the same city already exists, 
        /// it will be replaced; otherwise, a new record will be created.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task UpsertAsync(TemperatureEntity data)
        {
            await _collection.ReplaceOneAsync(
                    x => x.Id == data.Id,
                    data,
                    new ReplaceOptions { IsUpsert = true }
                    );
        }
    }
}
