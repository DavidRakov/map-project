using Map_project_server.Configuration;
using Map_project_server.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Map_project_server.Repositories;

public class ObjectRepository
{
    private readonly IMongoCollection<MapObject> _collection;

    public ObjectRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var db = client.GetDatabase(settings.Value.DatabaseName);
        _collection = db.GetCollection<MapObject>("objects");
    }

    public async Task<List<MapObject>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task CreateManyAsync(List<MapObject> objects) =>
        await _collection.InsertManyAsync(objects);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(o => o.Id == id);
}
