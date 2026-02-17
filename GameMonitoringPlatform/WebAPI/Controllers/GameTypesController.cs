using AutoMapper;
using AutoMapper.QueryableExtensions;
using Contracts.Dtos.GameType;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameTypesController : ControllerBase
{
    private readonly GamePlatformDbContext _db;
    private readonly LogService _log;
    private readonly IMapper _mapper;

    public GameTypesController(GamePlatformDbContext db, LogService log, IMapper mapper)
    {
        _db = db; _log = log; _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GameTypeDto>>> Get()
    {
        var list = await _db.GameTypes
            .OrderBy(t => t.Name)
            .ProjectTo<GameTypeDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameTypeDto>> GetById(int id)
    {
        var t = await _db.GameTypes.FindAsync(id);
        if (t == null) return NotFound();
        return Ok(_mapper.Map<GameTypeDto>(t));
    }

    [HttpPost]
    public async Task<ActionResult<GameTypeDto>> Create([FromBody] GameTypeCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        if (await _db.GameTypes.AnyAsync(x => x.Name == dto.Name))
            return Conflict(
                new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        ["Name"] = new[] { "This game type already exists." }
                    }
                )
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Duplicate"
                }
            );


        var t = _mapper.Map<GameType>(dto);
        _db.GameTypes.Add(t);
        await _db.SaveChangesAsync();

        _log.Info($"GameType created: {t.Name} (Id={t.Id})");

        return CreatedAtAction(nameof(GetById), new { id = t.Id }, _mapper.Map<GameTypeDto>(t));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GameTypeUpdateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (id != dto.Id) return BadRequest("Id mismatch.");

        var t = await _db.GameTypes.FindAsync(id);
        if (t == null) return NotFound();

        if (await _db.GameTypes.AnyAsync(x => x.Name == dto.Name && x.Id != id))
            return Conflict(
                new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        ["Name"] = new[] { "This game type already exists." }
                    }
                )
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Duplicate"
                }
            );

        _mapper.Map(dto, t);
        await _db.SaveChangesAsync();

        _log.Info($"GameType updated: {t.Name} (Id={t.Id})");

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _db.GameTypes.FindAsync(id);
        if (t == null) return NotFound();

        _db.GameTypes.Remove(t);
        await _db.SaveChangesAsync();

        _log.Info($"GameType deleted: {t.Name} (Id={t.Id})");

        return NoContent();
    }
}
