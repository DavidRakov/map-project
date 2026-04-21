using Map_project_server.Models;
using Map_project_server.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Map_project_server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ObjectsController : ControllerBase
{
    private readonly ObjectRepository _repo;

    public ObjectsController(ObjectRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _repo.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] List<MapObject> objects)
    {
        await _repo.CreateManyAsync(objects);
        return Ok(await _repo.GetAllAsync());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _repo.DeleteAsync(id);
        return Ok(await _repo.GetAllAsync());
    }
}
