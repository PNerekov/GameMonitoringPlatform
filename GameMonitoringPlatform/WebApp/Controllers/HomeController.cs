using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services.ApiClients;
using WebApp.Models;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly IGamesApiClient _games;
    private readonly IGenresApiClient _genres;

    public HomeController(IGamesApiClient games, IGenresApiClient genres)
    {
        _games = games;
        _genres = genres;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        // Grab 4 “popular” (newest) games
        var page = await _games.GetAsync(q: "", gameTypeId: null, genreId: null,
                                         page: 1, size: 4, sort: "-year");

        // Use TotalCount from the paged result for the LIVE game count
        var gamesCount = page?.TotalCount ?? 0;

        // Genres count 
        var genres = await _genres.GetAllAsync();
        var genresCount = genres?.Count ?? 0;

        var vm = new HomeVm
        {
            Popular = page?.Items ?? new List<Contracts.Dtos.Game.GameListItemDto>(),
            GamesCount = gamesCount,
            GenresCount = genresCount
        };

        return View(vm);
    }
}
