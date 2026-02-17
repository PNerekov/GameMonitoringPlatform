using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;
using Contracts.Dtos.Auth;
using System.Security.Cryptography;
using System.Text;
using WebAPI.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using static Org.BouncyCastle.Math.EC.ECCurve;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly GamePlatformDbContext _db;
    private readonly LogService _log;
    private readonly IConfiguration _config;
    public AuthController(GamePlatformDbContext db, LogService log, IConfiguration config)
    {
        _db = db; _log = log; _config = config; 
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest("Username and password are required.");

        var user = await _db.Gamers.Include(g => g.Role)
            .FirstOrDefaultAsync(g => g.Username == dto.Username);
        if (user == null)
        {
            _log.Warn($"Login failed: unknown user '{dto.Username}'");
            return Unauthorized();
        }

        var hash = Hash(dto.Password, user.PwdSalt);
        if (!string.Equals(hash, user.PwdHash, StringComparison.Ordinal))
        {
            _log.Warn($"Login failed: bad password for '{dto.Username}'");
            return Unauthorized();
        }

        _log.Info($"Login success for '{user.Username}' (role={user.Role.Name})");

        return Ok(new LoginResponseDto
        {
            GamerId = user.Id,
            Username = user.Username,
            Role = user.Role.Name,
            FullName = $"{user.FirstName} {user.LastName}".Trim(),
            Email = user.Email
        });
    }

    private static string Hash(string password, string salt)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
        return Convert.ToBase64String(bytes);
    }

    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponseDto>> Register([FromBody] RegisterRequestDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var exists = await _db.Gamers.AnyAsync(x => x.Username == dto.Username || x.Email == dto.Email);
        if (exists) return Conflict("Username or email already exists.");

        var salt = CreateSalt();
        var hash = Hash(dto.Password, salt);

        var userRoleId = await _db.Roles.Where(r => r.Name == "User").Select(r => r.Id).FirstAsync();

        var g = new Gamer
        {
            Username = dto.Username,
            Email = dto.Email,
            PwdSalt = salt,
            PwdHash = hash,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Phone = dto.Phone,
            RoleId = userRoleId
        };

        _db.Gamers.Add(g);
        await _db.SaveChangesAsync();

        _log.Info($"User registered: '{g.Username}' (id={g.Id})");

        return CreatedAtAction(nameof(Register), new { id = g.Id }, new RegisterResponseDto
        {
            GamerId = g.Id,
            Username = g.Username,
            Role = "User"
        });
    }

    private static string CreateSalt(int size = 16)
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(size));

    [HttpPost("forgot")]
    public async Task<ActionResult<ForgotPasswordResponseDto>> Forgot(
        [FromBody] ForgotPasswordRequestDto dto,
        [FromServices] LogService log,
        [FromServices] EmailService email,
        [FromServices] IOptions<SmtpOptions> smtp)
    {
        var response = new ForgotPasswordResponseDto
        {
            Sent = false,
            Message = "If an account exists, an email has been sent."
        };

        if (string.IsNullOrWhiteSpace(dto.UsernameOrEmail))
            return BadRequest(new ForgotPasswordResponseDto
            {
                Sent = false,
                Message = "Username or email is required."
            });

        var user = await _db.Gamers
            .FirstOrDefaultAsync(g => g.Username == dto.UsernameOrEmail || g.Email == dto.UsernameOrEmail);

        if (user == null)
            return Ok(response);

        // Create token & persist
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(24))
                    .Replace("+", "-").Replace("/", "_").TrimEnd('=');

        user.ResetToken = token;
        user.ResetTokenExpires = DateTime.UtcNow.AddMinutes(30);
        await _db.SaveChangesAsync();

        var link = $"{smtp.Value.ResetLinkBase}{Uri.EscapeDataString(token)}";
        log.Info($"Password reset requested for '{user.Username}'. Link: {link} (valid 30m)");

        // Try to send email
        try
        {
            var subject = "Reset your Game Platform password";
            var html =
                $"<p>Hello {System.Net.WebUtility.HtmlEncode(user.Username)},</p>" +
                $"<p>We received a request to reset your password. Click the link below to set a new one:</p>" +
                $"<p><a href=\"{link}\">{link}</a></p>" +
                $"<p>If you didn't request this, you can ignore this email.</p>";

            await email.SendAsync(user.Email, subject, html);

            response.Sent = true;
            response.DemoResetLink = null;
            return Ok(response);
        }
        catch (Exception ex)
        {
            // Log and include the link for dev convenience
            log.Error($"Failed to send reset email to {user.Email}: {ex.Message}");

            response.Sent = false;
            response.DemoResetLink = link;
            return Ok(response);
        }
    }


    [HttpPost("reset")]
    public async Task<ActionResult> Reset([FromBody] ResetPasswordRequestDto dto, [FromServices] LogService log)
    {
        if (string.IsNullOrWhiteSpace(dto.Token) || string.IsNullOrWhiteSpace(dto.NewPassword))
            return BadRequest("Token and new password are required.");

        var user = await _db.Gamers.FirstOrDefaultAsync(g => g.ResetToken == dto.Token);
        if (user == null || user.ResetTokenExpires == null || user.ResetTokenExpires < DateTime.UtcNow)
            return BadRequest("Invalid or expired token.");

        var salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
        using var sha = SHA256.Create();
        var hash = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(dto.NewPassword + salt)));

        user.PwdSalt = salt;
        user.PwdHash = hash;
        user.ResetToken = null;
        user.ResetTokenExpires = null;

        await _db.SaveChangesAsync();
        log.Info($"Password reset completed for '{user.Username}'.");
        return NoContent();
    }

    [HttpPost("token")]
    public async Task<ActionResult> Token([FromBody] LoginRequestDto dto)
    {
        // validate user
        var user = await _db.Gamers.Include(g => g.Role)
            .FirstOrDefaultAsync(g => g.Username == dto.Username);
        if (user == null) return Unauthorized();

        var hash = Hash(dto.Password, user.PwdSalt);
        if (hash != user.PwdHash) return Unauthorized();

        var jwt = _config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role?.Name ?? "User"),
        new Claim("GamerId", user.Id.ToString())
    };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(jwt["ExpiresMinutes"]!)),
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(new { token = tokenString });
    }

}
