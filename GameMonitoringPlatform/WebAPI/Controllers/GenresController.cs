using AutoMapper;
using AutoMapper.QueryableExtensions;
using Contracts.Dtos.Genre;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GenresController : ControllerBase
{
    private readonly GamePlatformDbContext _db;
    private readonly LogService _log;
    private readonly IMapper _mapper;

    public GenresController(GamePlatformDbContext db, LogService log, IMapper mapper)
    {
        _db = db; _log = log; _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<GenreDto>>> Get()
    {
        var list = await _db.Genres
            .OrderBy(g => g.Name)
            .ProjectTo<GenreDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GenreDto>> GetById(int id)
    {
        var g = await _db.Genres.FindAsync(id);
        if (g == null) return NotFound();
        return Ok(_mapper.Map<GenreDto>(g));
    }

    [HttpPost]
    public async Task<ActionResult<GenreDto>> Create([FromBody] GenreCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        if (await _db.Genres.AnyAsync(x => x.Name == dto.Name))
            return Conflict(
                new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        ["Name"] = new[] { "This genre already exists." }
                    }
                )
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Duplicate"
                }
            );


        var g = _mapper.Map<Genre>(dto);
        _db.Genres.Add(g);
        await _db.SaveChangesAsync();

        _log.Info($"Genre created: {g.Name} (Id={g.Id})");

        return CreatedAtAction(nameof(GetById), new { id = g.Id }, _mapper.Map<GenreDto>(g));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GenreUpdateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (id != dto.Id) return BadRequest("Id mismatch.");

        var g = await _db.Genres.FindAsync(id);
        if (g == null) return NotFound();

        if (await _db.Genres.AnyAsync(x => x.Name == dto.Name && x.Id != id))
            return Conflict(
                new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        ["Name"] = new[] { "This genre already exists." }
                    }
                )
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Duplicate"
                }
            );


        _mapper.Map(dto, g);
        await _db.SaveChangesAsync();

        _log.Info($"Genre updated: {g.Name} (Id={g.Id})");

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var g = await _db.Genres.FindAsync(id);
        if (g == null) return NotFound();

        _db.Genres.Remove(g);
        await _db.SaveChangesAsync();

        _log.Info($"Genre deleted: {g.Name} (Id={g.Id})");

        return NoContent();
    }
}
