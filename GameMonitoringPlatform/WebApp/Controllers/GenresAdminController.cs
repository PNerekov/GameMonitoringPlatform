using Microsoft.AspNetCore.Mvc;
using Contracts.Dtos.Genre;
using Microsoft.AspNetCore.Authorization;

[Authorize(Roles = "Admin")]
public class GenresAdminController : Controller
{
    private readonly IGenresApiClient _genres;
    public GenresAdminController(IGenresApiClient genres) => _genres = genres;

    public async Task<IActionResult> Index()
        => View(await _genres.GetAsync());

    public IActionResult Create() => View(new GenreCreateDto());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GenreCreateDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var res = await _genres.CreateRawAsync(dto);
        if (res.IsSuccessStatusCode)
            return RedirectToAction(nameof(Index));

        if ((int)res.StatusCode == 409)
        {
            // Try to read field-specific problem details
            var pd = await res.Content.ReadFromJsonAsync<ValidationProblemDetails>();
            var msg = pd?.Errors != null && pd.Errors.TryGetValue("Name", out var arr)
                ? arr.FirstOrDefault() ?? "This genre already exists."
                : "This genre already exists.";

            ModelState.AddModelError(nameof(dto.Name), msg);
            return View(dto);
        }

        ModelState.AddModelError("", "Unexpected API error.");
        return View(dto);
    }
}
