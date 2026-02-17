using AutoMapper;
using AutoMapper.QueryableExtensions;
using Contracts.Dtos.Common;
using Contracts.Dtos.Game;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly GamePlatformDbContext _db;
    private readonly LogService _log;
    private readonly IMapper _mapper;

    public GamesController(GamePlatformDbContext db, LogService log, IMapper mapper)
    {
        _db = db;
        _log = log;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<GameListItemDto>>> Get(
        [FromQuery] string? q,
        [FromQuery] int? gameTypeId,
        [FromQuery] int? genreId,
        [FromQuery] int page = 1,
        [FromQuery] int size = 10,
        [FromQuery] string? sort = "name")
    {
        page = page < 1 ? 1 : page;
        size = size < 1 ? 10 : size;

        var query = _db.Games.AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(g => g.Name.Contains(q) || g.Studio.Contains(q));

        if (gameTypeId.HasValue)
            query = query.Where(g => g.GameTypeId == gameTypeId.Value);

        if (genreId.HasValue)
            query = query.Where(g => g.Genres.Any(ge => ge.Id == genreId.Value));

        query = (sort ?? "name").ToLower() switch
        {
            "year" => query.OrderBy(g => g.ReleaseYear).ThenBy(g => g.Name),
            "studio" => query.OrderBy(g => g.Studio).ThenBy(g => g.Name),
            _ => query.OrderBy(g => g.Name)
        };

        var total = await query.CountAsync();

        var items = await query
            .ProjectTo<GameListItemDto>(_mapper.ConfigurationProvider)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return Ok(new PagedResult<GameListItemDto>
        {
            Page = page,
            Size = size,
            TotalCount = total,
            Items = items
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameDetailsDto>> GetById(int id)
    {
        var g = await _db.Games
            .Include(x => x.GameType)
            .Include(x => x.Genres)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (g == null) return NotFound();
        return Ok(_mapper.Map<GameDetailsDto>(g));
    }

    [HttpPost]
    public async Task<ActionResult<GameDetailsDto>> Create([FromBody] GameCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Name is required.");

        if (await _db.Games.AnyAsync(x => x.Name == dto.Name))
            return Conflict("Game name must be unique.");

        var game = _mapper.Map<Game>(dto);

        if (dto.GenreIds?.Count > 0)
        {
            var genres = await _db.Genres.Where(ge => dto.GenreIds.Contains(ge.Id)).ToListAsync();
            foreach (var ge in genres) game.Genres.Add(ge);
        }

        _db.Games.Add(game);
        await _db.SaveChangesAsync();
        _log.Info($"Game created: {game.Name} (Id={game.Id})");

        var reloaded = await _db.Games
            .Include(x => x.GameType)
            .Include(x => x.Genres)
            .FirstAsync(x => x.Id == game.Id);

        return CreatedAtAction(nameof(GetById), new { id = reloaded.Id }, _mapper.Map<GameDetailsDto>(reloaded));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] GameUpdateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (id != dto.Id) return BadRequest("Id mismatch.");

        var game = await _db.Games.Include(g => g.Genres).FirstOrDefaultAsync(g => g.Id == id);
        if (game == null) return NotFound();

        if (await _db.Games.AnyAsync(x => x.Name == dto.Name && x.Id != id))
            return Conflict("Game name must be unique.");

        _mapper.Map(dto, game);
        game.UpdatedAt = DateTime.UtcNow;

        var requestedIds = (dto.GenreIds ?? new()).Distinct().ToHashSet();
        var existingIds = game.Genres.Select(ge => ge.Id).ToHashSet();

        foreach (var ge in game.Genres.Where(ge => !requestedIds.Contains(ge.Id)).ToList())
            game.Genres.Remove(ge);

        var toAdd = await _db.Genres.Where(ge => requestedIds.Except(existingIds).Contains(ge.Id)).ToListAsync();
        foreach (var ge in toAdd) game.Genres.Add(ge);

        await _db.SaveChangesAsync();
        _log.Info($"Game updated: {game.Name} (Id={game.Id})");

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var game = await _db.Games.FindAsync(id);
        if (game == null) return NotFound();

        _db.Games.Remove(game);
        await _db.SaveChangesAsync();
        _log.Info($"Game deleted: {game.Name} (Id={game.Id})");

        return NoContent();
    }
}
