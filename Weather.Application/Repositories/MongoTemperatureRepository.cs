using MongoDB.Driver;
using Weather.Core.Interfaces.Repositories;
using Weather.Core.Models;

namespace Weather.Application.Repositories
{
    public class MongoTemperatureRepository : ITemperatureRepository
    {
        private readonly IMongoCollection<TemperatureEntity> _collection;

        public MongoTemperatureRepository(IMongoClient client)
        {
            var db = client.GetDatabase("weather");
            _collection = db.GetCollection<TemperatureEntity>("temperature");
        }

        public async Task<TemperatureEntity?> GetAsync(string city)
        {
            return await _collection
                .Find(x => x.Id == city)
                .FirstOrDefaultAsync();
        }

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
