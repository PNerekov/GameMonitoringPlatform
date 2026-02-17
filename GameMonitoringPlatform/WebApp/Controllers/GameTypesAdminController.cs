using Microsoft.AspNetCore.Mvc;
using Contracts.Dtos.GameType;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Admin")]
public class GameTypesAdminController : Controller
{
    private readonly IGameTypesApiClient _types;
    public GameTypesAdminController(IGameTypesApiClient types) => _types = types;

    public async Task<IActionResult> Index()
        => View(await _types.GetAsync());

    public IActionResult Create() => View(new GameTypeCreateDto());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GameTypeCreateDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var resp = await _types.CreateRawAsync(dto);

        if (resp.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        if (resp.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            ModelState.AddModelError(nameof(dto.Name), "This game type already exists.");
            return View(dto);
        }

        ModelState.AddModelError("", $"API error ({resp.StatusCode})");
        return View(dto);
    }
}
