using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Contracts.Dtos.Review;
using WebAPI.Models;
using WebAPI.Services;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly GamePlatformDbContext _db;
    private readonly IConfiguration _cfg;
    private readonly LogService _log;
    private readonly IMapper _mapper;

    public ReviewsController(GamePlatformDbContext db, IConfiguration cfg, LogService log, IMapper mapper)
    {
        _db = db; _cfg = cfg; _log = log; _mapper = mapper;
    }

    // Helper to get current GamerId from JWT/cookie
    private int? CurrentGamerId =>
        int.TryParse(User.FindFirstValue("GamerId"), out var id) ? id : null;

    [HttpPost]
    public async Task<ActionResult<ReviewListItemDto>> Create([FromBody] ReviewCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        // one review per user per game
        var exists = await _db.Reviews.AnyAsync(r => r.GameId == dto.GameId && r.GamerId == dto.GamerId);
        if (exists) return Conflict("You already reviewed this game.");

        var r = new Review
        {
            GamerId = dto.GamerId,
            GameId = dto.GameId,
            Rating = dto.Rating,
            Title = dto.Title,
            Body = dto.Body,
            Approved = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _db.Reviews.Add(r);
        await _db.SaveChangesAsync();

        _log.Info($"Review created (id={r.Id}) by gamer {r.GamerId} for game {r.GameId}, approved={r.Approved}.");

        // Map entity -> DTO (profile should fill GamerName, GameName via navs)
        // requery through ProjectTo so nav fields are available
        var dtoOut = await _db.Reviews
            .Where(x => x.Id == r.Id)
            .ProjectTo<ReviewListItemDto>(_mapper.ConfigurationProvider)
            .FirstAsync();

        return CreatedAtAction(nameof(ByGame), new { gameId = r.GameId }, dtoOut);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult> Update(int id, [FromBody] ReviewUpdateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var me = CurrentGamerId;
        if (me is null) return Unauthorized();

        var r = await _db.Reviews.FirstOrDefaultAsync(x => x.Id == id);
        if (r == null) return NotFound();
        if (r.GamerId != me && !User.IsInRole("Admin")) return Forbid();

        r.Rating = dto.Rating;
        r.Title = dto.Title;
        r.Body = dto.Body;
        r.UpdatedAt = DateTime.UtcNow;

        // If user edits their review, drop approval so admin re-checks
        if (!User.IsInRole("Admin")) r.Approved = false;

        await _db.SaveChangesAsync();
        _log.Info($"Review updated (id={r.Id}) by gamer {r.GamerId}, approved now={r.Approved}.");
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(
        int id,
        [FromHeader(Name = "X-Admin-Key")] string? key)
    {
        var adminOk = key == _cfg["AdminKey"];
        var me = CurrentGamerId;

        var r = await _db.Reviews.FirstOrDefaultAsync(x => x.Id == id);
        if (r == null) return NotFound();

        if (!adminOk)
        {
            if (me is null) return Unauthorized();
            if (r.GamerId != me && !User.IsInRole("Admin")) return Forbid();
        }

        _db.Reviews.Remove(r);
        await _db.SaveChangesAsync();
        _log.Warn($"Review deleted (id={id}) by {(adminOk ? "ADMIN key" : $"user {me}")}.");
        return NoContent();
    }

    [HttpPut("{id:int}/approve")]
    public async Task<ActionResult> Approve(int id, [FromHeader(Name = "X-Admin-Key")] string? key)
    {
        if (key != _cfg["AdminKey"]) return Unauthorized();

        var r = await _db.Reviews.FirstOrDefaultAsync(x => x.Id == id);
        if (r == null) return NotFound();

        r.Approved = true;
        r.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        _log.Info($"Review approved (id={r.Id}) by ADMIN key.");
        return NoContent();
    }

    [HttpPut("{id:int}/unapprove")]
    public async Task<ActionResult> Unapprove(int id, [FromHeader(Name = "X-Admin-Key")] string? key)
    {
        if (key != _cfg["AdminKey"]) return Unauthorized();

        var r = await _db.Reviews.FirstOrDefaultAsync(x => x.Id == id);
        if (r == null) return NotFound();

        r.Approved = false;
        r.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        _log.Warn($"Review unapproved (id={r.Id}) by ADMIN key.");
        return NoContent();
    }

    [HttpGet("by-game/{gameId:int}")]
    public async Task<ActionResult<IEnumerable<ReviewListItemDto>>> ByGame(
        int gameId, [FromQuery] int n = 50, [FromQuery] int? me = null, [FromQuery] bool all = false)
    {
        n = Math.Clamp(n, 1, 200);

        IQueryable<Review> q = _db.Reviews
            .Where(r => r.GameId == gameId)
            .OrderByDescending(r => r.CreatedAt)
            .Take(n);

        if (!all)
        {
            if (me.HasValue)
            {
                // author sees their pending + all approved
                q = q.Where(r => r.Approved == true || r.GamerId == me.Value);
            }
            else
            {
                // anonymous/other users – only approved
                q = q.Where(r => r.Approved == true);
            }
        }

        var list = await q.ProjectTo<ReviewListItemDto>(_mapper.ConfigurationProvider).ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReviewListItemDto>> GetById(
        int id,
        [FromHeader(Name = "X-Admin-Key")] string? key)
    {
        var adminOk = key == _cfg["AdminKey"];
        var me = CurrentGamerId;

        // first, fetch minimal info for auth logic
        var info = await _db.Reviews
            .Where(r => r.Id == id)
            .Select(r => new { r.Id, r.GamerId, r.Approved })
            .FirstOrDefaultAsync();

        if (info == null) return NotFound();

        if (!adminOk)
        {
            // Only author can see pending (unapproved) review; others only approved
            if (info.Approved != true && (me is null || info.GamerId != me))
                return Forbid();
        }

        var dto = await _db.Reviews
            .Where(r => r.Id == id)
            .ProjectTo<ReviewListItemDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        if (dto == null) return NotFound();
        return Ok(dto);
    }
}
