using Map_project_server.Configuration;
using Map_project_server.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace Map_project_server.Repositories;

public class PolygonRepository
{
    private readonly IMongoCollection<Polygon> _collection;

    public PolygonRepository(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var db = client.GetDatabase(settings.Value.DatabaseName);
        _collection = db.GetCollection<Polygon>("polygons");
    }

    public async Task<List<Polygon>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task CreateAsync(Polygon polygon) =>
        await _collection.InsertOneAsync(polygon);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(p => p.Id == id);

    public async Task DeleteAllAsync() =>
        await _collection.DeleteManyAsync(_ => true);
}
