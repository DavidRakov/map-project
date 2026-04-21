using Map_project_server.Models;
using Map_project_server.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Map_project_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PolygonsController : ControllerBase
{
    private readonly PolygonRepository _repo;

    public PolygonsController(PolygonRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _repo.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Polygon polygon)
    {
        await _repo.CreateAsync(polygon);
        return Ok(await _repo.GetAllAsync());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _repo.DeleteAsync(id);
        return Ok(await _repo.GetAllAsync());
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAll()
    {
        await _repo.DeleteAllAsync();
        return Ok();
    }
}
