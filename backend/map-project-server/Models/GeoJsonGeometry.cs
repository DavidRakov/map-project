namespace Map_project_server.Models;

public class GeoJsonGeometry
{
    public string Type { get; set; } = "Polygon";
    public List<List<double[]>> Coordinates { get; set; } = new();
}

public class GeoJsonPoint
{
    public string Type { get; set; } = "Point";
    public double[] Coordinates { get; set; } = new double[2];
}
