using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Contracts.Dtos.Auth;
using WebApp.Models;
using System.Text.RegularExpressions;

namespace WebApp.Controllers;

public class UserController : Controller
{
    private readonly IAuthApiClient _auth;
    public UserController(IAuthApiClient auth) => _auth = auth;

    [HttpGet]
    public IActionResult Login(string? returnUrl) => View(new LoginRequestDto { Username = "", Password = "" });

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequestDto vm, string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(vm.Username) || string.IsNullOrWhiteSpace(vm.Password))
        {
            ModelState.AddModelError("", "Username and password are required.");
            return View(vm);
        }

        var res = await _auth.LoginAsync(vm);
        if (res == null)
        {
            ModelState.AddModelError("", "Invalid username or password.");
            return View(vm);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, res.Username),
            new Claim(ClaimTypes.Role, res.Role),
            new Claim("GamerId", res.GamerId.ToString())
        };

        var id = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(id));

        var role = User.Claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Role)?.Value
                   ?? "";

        if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            // Admin users -> GameTypesAdmin
            return RedirectToAction("Index", "GameTypesAdmin");
        }
        else
        {
            // Regular users -> Games list
            return RedirectToAction("Index", "Game");
        }
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Register()
        => View(new RegisterRequestDto());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterRequestDto dto)
    {
        var repeat = Request.Form["RepeatPassword"].ToString();

        // Password complexity
        var strong = Regex.IsMatch(dto?.Password ?? "",
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$");

        if (!strong)
            ModelState.AddModelError(nameof(dto.Password),
                "Password must be at least 8 characters and include one uppercase, one lowercase, and one number.");

        if (!string.Equals(dto?.Password, repeat, StringComparison.Ordinal))
            ModelState.AddModelError("RepeatPassword", "Passwords do not match.");

        if (!ModelState.IsValid)
            return View(dto);

        // call WebAPI
        var res = await _auth.RegisterAsync(dto);

        if (!res.Ok)
        {
            // API sent validation errors?
            if (res.ModelErrors != null)
            {
                foreach (var kv in res.ModelErrors)
                    foreach (var msg in kv.Value)
                        ModelState.AddModelError(kv.Key, msg);
            }
            else
            {
                ModelState.AddModelError(string.Empty,
                    $"Registration failed (status {res.StatusCode}).");
            }

            return View(dto);
        }

        TempData["msg"] = "Account created. Please sign in.";
        return RedirectToAction("Login");
    }



    public IActionResult Forbidden() => View();

    [HttpGet]
    public IActionResult Forgot() => View(new ForgotPasswordRequestDto());

    [HttpPost]
    public async Task<IActionResult> Forgot(ForgotPasswordRequestDto vm)
    {
        var res = await _auth.ForgotAsync(vm);
        ViewBag.Sent = true;
        return View(vm);
    }

    [HttpGet]
    public IActionResult Reset(string token)
    {
        if (string.IsNullOrEmpty(token)) return BadRequest();
        return View(new ResetPasswordRequestDto { Token = token });
    }

    [HttpPost]
    public async Task<IActionResult> Reset(ResetPasswordRequestDto vm)
    {
        if (string.IsNullOrWhiteSpace(vm.NewPassword))
        {
            ModelState.AddModelError("NewPassword", "Password is required.");
            return View(vm);
        }

        var ok = await _auth.ResetAsync(vm);
        if (!ok)
        {
            ModelState.AddModelError("", "Invalid or expired token.");
            return View(vm);
        }
        TempData["msg"] = "Password changed. Please log in.";
        return RedirectToAction("Login");
    }

}
