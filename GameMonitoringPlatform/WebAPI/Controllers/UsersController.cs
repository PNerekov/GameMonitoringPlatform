using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Contracts.Dtos.User;
using WebAPI.Models;
using WebAPI.Services;
using Contracts.Dtos.Admin;
using Contracts.Dtos.Common;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Text;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly GamePlatformDbContext _db;
    private readonly IConfiguration _cfg;
    private readonly LogService _log;
    private readonly IMapper _mapper;

    public UsersController(GamePlatformDbContext db, IConfiguration cfg, LogService log, IMapper mapper)
    {
        _db = db; _cfg = cfg; _log = log; _mapper = mapper;
    }

    private bool AdminHeaderOk(string? key) => !string.IsNullOrEmpty(key) && key == _cfg["AdminKey"];

    [HttpGet("admin")]
    public async Task<ActionResult<UserProfileDto>> GetAdmin([FromHeader(Name = "X-Admin-Key")] string? key)
    {
        if (!AdminHeaderOk(key)) return Unauthorized();

        var admin = await _db.Gamers
            .Include(g => g.Role)
            .Where(g => g.Role.Name == "Admin")
            .OrderBy(g => g.Id)
            .FirstOrDefaultAsync();

        if (admin == null) return NotFound();

        var dto = _mapper.Map<UserProfileDto>(admin);
        return Ok(dto);
    }

    [HttpPut("admin")]
    public async Task<ActionResult> UpdateAdmin(
        [FromHeader(Name = "X-Admin-Key")] string? key,
        [FromBody] UserProfileUpdateDto dto)
    {
        if (!AdminHeaderOk(key)) return Unauthorized();
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var admin = await _db.Gamers
            .Include(g => g.Role)
            .Where(g => g.Role.Name == "Admin")
            .OrderBy(g => g.Id)
            .FirstOrDefaultAsync();

        if (admin == null) return NotFound();

        admin.Email = dto.Email;
        admin.FirstName = dto.FirstName;
        admin.LastName = dto.LastName;
        admin.Phone = dto.Phone;

        await _db.SaveChangesAsync();
        _log.Info($"Admin profile updated (id={admin.Id}, user={admin.Username}).");

        return NoContent();
    }

    private async Task<UserProfileDto?> ToDto(int id)
    {
        var g = await _db.Gamers.FirstOrDefaultAsync(x => x.Id == id);
        return g == null ? null : _mapper.Map<UserProfileDto>(g);
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> GetMe(
        [FromHeader(Name = "X-User-Id")] int? userId)
    {
        if (userId is null || userId <= 0) return Unauthorized();
        var dto = await ToDto(userId.Value);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPut("me")]
    public async Task<ActionResult> UpdateMe(
        [FromHeader(Name = "X-User-Id")] int? userId,
        [FromBody] UserProfileUpdateDto dto)
    {
        if (userId is null || userId <= 0) return Unauthorized();
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var g = await _db.Gamers.FirstOrDefaultAsync(x => x.Id == userId.Value);
        if (g == null) return NotFound();

        g.Email = dto.Email;
        g.FirstName = dto.FirstName;
        g.LastName = dto.LastName;
        g.Phone = dto.Phone;

        await _db.SaveChangesAsync();

        _log.Info($"User profile updated (id={g.Id}, user={g.Username}).");
        return NoContent();
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<AdminUserListItemDto>>> GetUsers(
    [FromHeader(Name = "X-Admin-Key")] string? key,
    [FromQuery] string? q,
    [FromQuery] int page = 1,
    [FromQuery] int size = 10)
    {
        if (!AdminHeaderOk(key)) return Unauthorized();
        page = page < 1 ? 1 : page;
        size = size < 1 ? 10 : size;

        var gamers = _db.Gamers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            gamers = gamers.Where(g => g.Username.Contains(q) || g.Email.Contains(q));

        var total = await gamers.CountAsync();

        var items = await gamers
            .OrderBy(g => g.Username)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(g => new AdminUserListItemDto
            {
                Id = g.Id,
                Username = g.Username,
                Email = g.Email,
                ReviewsCount = _db.Reviews.Count(r => r.GamerId == g.Id)
            })
            .ToListAsync();

        return Ok(new PagedResult<AdminUserListItemDto>
        {
            Page = page,
            Size = size,
            TotalCount = total,
            Items = items
        });
    }

    [HttpGet("{id:int}/reviews")]
    public async Task<ActionResult<IEnumerable<AdminUserReviewItemDto>>> GetUserReviews(
        int id,
        [FromHeader(Name = "X-Admin-Key")] string? key,
        [FromQuery] int n = 50)
    {
        if (!AdminHeaderOk(key)) return Unauthorized();
        n = Math.Clamp(n, 1, 200);

        var list = await _db.Reviews
            .Where(r => r.GamerId == id)
            .OrderByDescending(r => r.CreatedAt)
            .Take(n)
            .Select(r => new AdminUserReviewItemDto
            {
                Id = r.Id,
                GameId = r.GameId,
                GameName = _db.Games.Where(g => g.Id == r.GameId).Select(g => g.Name).FirstOrDefault() ?? "(deleted)",
                Rating = r.Rating,
                Title = r.Title,
                Approved = r.Approved,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(list);
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePasswordDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var user = await _db.Gamers.FirstOrDefaultAsync(g => g.Id == id);
        if (user == null) return NotFound();

        // verify old password
        var oldHash = Hash(dto.OldPassword, user.PwdSalt);
        if (!string.Equals(oldHash, user.PwdHash, StringComparison.Ordinal))
            return BadRequest("Old password is incorrect.");

        // strength check
        if (!Regex.IsMatch(dto.NewPassword ?? "", @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$"))
            return BadRequest("Password must be at least 8 chars and include upper, lower, and a number.");

        var salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
        var newHash = Hash(dto.NewPassword!, salt);

        user.PwdSalt = salt;
        user.PwdHash = newHash;
        await _db.SaveChangesAsync();

        _log.Info($"User {user.Username} changed password.");
        return NoContent();
    }
    private static string Hash(string password, string salt)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
        return Convert.ToBase64String(bytes);
    }
}
