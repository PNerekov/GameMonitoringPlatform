using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services.ApiClients;
using Contracts.Dtos.User;

[Authorize]
[Route("[controller]")]
public class ProfileController : Controller
{
    private readonly IUsersApiClient _users;
    public ProfileController(IUsersApiClient users) => _users = users;

    private int? CurrentGamerId =>
        int.TryParse(User.Claims.FirstOrDefault(c => c.Type == "GamerId")?.Value, out var id) ? id : null;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var meId = CurrentGamerId;
        if (meId is null) return RedirectToAction("Login", "User");

        var me = await _users.GetMeAsync(meId.Value);   // <-- pass id
        if (me is null) return RedirectToAction("Login", "User");

        return View("Profile", me);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(UserProfileUpdateDto dto)
    {
        var meId = CurrentGamerId;
        if (meId is null) return Unauthorized();

        if (!ModelState.IsValid)
        {
            var current = await _users.GetMeAsync(meId.Value); 
            return View("Profile", current);
        }

        var ok = await _users.UpdateMeAsync(meId.Value, dto);  
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "Failed to save profile.");
            var current = await _users.GetMeAsync(meId.Value);
            return View("Profile", current);
        }

        TempData["msg"] = "Profile updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("ChangePassword")]
    public IActionResult ChangePassword() => View("ChangePassword");

    [HttpPost("ChangePassword")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePasswordPost(string oldPassword, string newPassword, string repeatPassword)
    {
        if (string.IsNullOrWhiteSpace(oldPassword))
            ModelState.AddModelError(nameof(oldPassword), "Old password is required.");

        if (!Regex.IsMatch(newPassword ?? "", @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$"))
            ModelState.AddModelError(nameof(newPassword),
                "Password must be at least 8 characters and include one uppercase, one lowercase, and one number.");

        if (!string.Equals(newPassword, repeatPassword, StringComparison.Ordinal))
            ModelState.AddModelError(nameof(repeatPassword), "Passwords do not match.");

        if (!ModelState.IsValid) return View("ChangePassword");

        var meId = CurrentGamerId;
        if (meId is null) return Unauthorized();

        var ok = await _users.ChangePasswordAsync(meId.Value, new ChangePasswordDto
        {
            OldPassword = oldPassword,
            NewPassword = newPassword
        });

        if (!ok)
        {
            ModelState.AddModelError(string.Empty, "Change password failed. Check your old password.");
            return View("ChangePassword");
        }

        TempData["msg"] = "Password changed successfully.";
        return RedirectToAction(nameof(Index));
    }
}
