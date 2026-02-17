using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(
    AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
    Roles = "Admin"
)]
public class LogsController : ControllerBase
{
    private readonly GamePlatformDbContext _db;
    public LogsController(GamePlatformDbContext db) => _db = db;

    [HttpGet("get")]
    public async Task<ActionResult<IEnumerable<Log>>> Get([FromQuery] int n = 25)
    {
        n = Math.Clamp(n, 1, 200);
        var logs = await _db.Logs
            .OrderByDescending(l => l.Timestamp)
            .Take(n).ToListAsync();
        return Ok(logs);
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> Count()
    {
        var count = await _db.Logs.CountAsync();
        return Ok(count);
    }
}
