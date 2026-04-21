using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Map_project_server.Models;

public class Polygon
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public GeoJsonGeometry Geometry { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
