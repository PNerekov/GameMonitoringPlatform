using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Infrastructure;

public static class DbSeeder
{
    public static async Task SeedAsync(GamePlatformDbContext db, IConfiguration cfg, LogService log)
    {
        // 1) Ensure roles
        var adminRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
        var userRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == "User");
        if (adminRole is null) { adminRole = new Role { Name = "Admin" }; db.Roles.Add(adminRole); }
        if (userRole is null) { userRole = new Role { Name = "User" }; db.Roles.Add(userRole); }
        if (db.ChangeTracker.HasChanges()) await db.SaveChangesAsync();

        // 2) If ANY admin exists, stop
        var anyAdmin = await db.Gamers.Include(g => g.Role).AnyAsync(g => g.Role.Name == "Admin");
        if (anyAdmin) return;

        // 3) Bootstrap admin if enabled
        if (!cfg.GetValue<bool>("Bootstrap:Enabled")) return;

        var username = cfg["Bootstrap:AdminUsername"] ?? "AdminUser";
        var email = cfg["Bootstrap:AdminEmail"] ?? "admin@example.com";
        var pwd = cfg["Bootstrap:AdminPassword"] ?? "Admin123!";
        var first = cfg["Bootstrap:AdminFirstName"] ?? "Admin";
        var last = cfg["Bootstrap:AdminLastName"] ?? "User";
        var phone = cfg["Bootstrap:AdminPhone"] ?? "";

        var salt = CreateSalt(16);
        var hash = Hash(pwd, salt);

        var admin = new Gamer
        {
            Username = username,
            Email = email,
            FirstName = first,
            LastName = last,
            Phone = phone,
            RoleId = adminRole!.Id,
            PwdSalt = salt,
            PwdHash = hash
        };

        db.Gamers.Add(admin);
        await db.SaveChangesAsync();

        var adminKey = cfg["AdminKey"] ?? "(not set)";
        log.Info($"Bootstrap admin created: {username} / {email}. Use AdminKey for privileged endpoints: {adminKey}");
    }

    private static string CreateSalt(int size = 16)
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(size));

    private static string Hash(string password, string salt)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password + salt));
        return Convert.ToBase64String(bytes);
    }
}
