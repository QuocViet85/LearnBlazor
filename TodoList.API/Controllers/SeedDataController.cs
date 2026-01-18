using Data;
using Microsoft.AspNetCore.Mvc;

namespace Controllers;

[ApiController]
public class SeedDataController : ControllerBase
{
    private TodoListDbContext _dbContext;
    public SeedDataController(TodoListDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    [HttpGet("/seeddata")]
    public async Task<IActionResult> SeedData()
    {
        await TodoListDbContextSeed.SeedAsync(_dbContext);
        return Ok();
    }
}