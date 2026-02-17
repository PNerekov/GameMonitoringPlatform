using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Contracts.Dtos.Game;
using WebApp.Models;
using Contracts.Dtos.Review;
using Microsoft.AspNetCore.Authorization;

public class GameController : Controller
{
    private readonly IGamesApiClient _games;
    private readonly IGenresApiClient _genres;
    private readonly IGameTypesApiClient _types;

    private readonly IReviewsApiClient _reviews;
    public GameController(IGamesApiClient games, IGenresApiClient genres, IGameTypesApiClient types, IReviewsApiClient reviews)
    {
        _games = games; _genres = genres; _types = types; _reviews = reviews;
    }


    public async Task<IActionResult> Index(string? q, int? gameTypeId, int? genreId, int page = 1, int size = 10, string? sort = "name")
    {
        var result = await _games.GetAsync(q, gameTypeId, genreId, page, size, sort);

        // dropdown data
        var types = await _types.GetAsync();
        var genres = await _genres.GetAsync();
        ViewBag.GameTypes = new SelectList(types, "Id", "Name", gameTypeId);
        ViewBag.Genres = new SelectList(genres, "Id", "Name", genreId);

        // paging info
        ViewBag.Total = result.TotalCount;
        ViewBag.Page = result.Page;
        ViewBag.Size = result.Size;

        // preserve current filters for pagination links
        ViewBag.Q = q;
        ViewBag.Sort = sort;
        ViewBag.SelType = gameTypeId;
        ViewBag.SelGenre = genreId;

        return View(result);
    }

    //Create
    [Authorize]
    public async Task<IActionResult> Create()
    {
        var vm = await BuildEditVm();
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(GameEditVM vm)
    {
        if (!ModelState.IsValid)
        {
            await FillLookups(vm);
            return View(vm);
        }

        var created = await _games.CreateAsync(new GameCreateDto
        {
            Name = vm.Name,
            Description = vm.Description,
            ReleaseYear = vm.ReleaseYear,
            AvgPlaytimeMinutes = vm.AvgPlaytimeMinutes,
            Studio = vm.Studio,
            CoverImageUrl = vm.CoverImageUrl,
            GameTypeId = vm.GameTypeId,
            GenreIds = vm.GenreIds
        });

        if (created == null)
        {
            ModelState.AddModelError("", "API error creating game (conflict or bad request).");
            await FillLookups(vm);
            return View(vm);
        }

        TempData["msg"] = "Game created.";
        return RedirectToAction(nameof(Index));
    }

    //Edit
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var g = await _games.GetByIdAsync(id);
        if (g == null) return NotFound();

        var types = await _types.GetAsync();
        var genres = await _genres.GetAsync();

        var vm = new GameEditVM
        {
            Id = g.Id,
            Name = g.Name,
            Description = g.Description,
            ReleaseYear = g.ReleaseYear,
            AvgPlaytimeMinutes = g.AvgPlaytimeMinutes,
            Studio = g.Studio,
            CoverImageUrl = g.CoverImageUrl,
            GameTypeId = types.First(t => t.Name == g.GameType).Id,
            GenreIds = g.Genres.Select(gn => genres.First(x => x.Name == gn).Id).ToList(),
            GameTypes = types.Select(t => new SelectListItem(t.Name, t.Id.ToString(), t.Name == g.GameType)),
            Genres = genres.Select(ge => new SelectListItem(ge.Name, ge.Id.ToString(), g.Genres.Contains(ge.Name)))
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(GameEditVM vm)
    {
        if (!ModelState.IsValid) { await FillLookups(vm); return View(vm); }

        var ok = await _games.UpdateAsync(vm.Id, new GameUpdateDto
        {
            Id = vm.Id,
            Name = vm.Name,
            Description = vm.Description,
            ReleaseYear = vm.ReleaseYear,
            AvgPlaytimeMinutes = vm.AvgPlaytimeMinutes,
            Studio = vm.Studio,
            CoverImageUrl = vm.CoverImageUrl,
            GameTypeId = vm.GameTypeId,
            GenreIds = vm.GenreIds
        });

        if (!ok)
        {
            ModelState.AddModelError("", "API error updating game (conflict or not found).");
            await FillLookups(vm);
            return View(vm);
        }

        TempData["msg"] = "Game updated.";
        return RedirectToAction(nameof(Index));
    }

    // Delete (POST to avoid accidental GET deletes; add a small form/button in list)
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _games.DeleteAsync(id);
        TempData["msg"] = "Game deleted.";
        return RedirectToAction(nameof(Index));
    }

    // helpers
    private async Task<GameEditVM> BuildEditVm() => new()
    {
        GameTypes = (await _types.GetAsync()).Select(t => new SelectListItem(t.Name, t.Id.ToString())),
        Genres = (await _genres.GetAsync()).Select(g => new SelectListItem(g.Name, g.Id.ToString()))
    };

    private async Task FillLookups(GameEditVM vm)
    {
        var types = await _types.GetAsync();
        var genres = await _genres.GetAsync();
        vm.GameTypes = types.Select(t => new SelectListItem(t.Name, t.Id.ToString(), t.Id == vm.GameTypeId));
        vm.Genres = genres.Select(g => new SelectListItem(g.Name, g.Id.ToString(), vm.GenreIds.Contains(g.Id)));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var game = await _games.GetByIdAsync(id);
        if (game == null) return NotFound();

        int? me = null;
        if (int.TryParse(User.Claims.FirstOrDefault(c => c.Type == "GamerId")?.Value, out var gid))
            me = gid;

        var isAdmin = User.IsInRole("Admin");
        var reviews = await _reviews.GetForGameAsync(id, 50, isAdmin ? null : me, all: isAdmin);

        var vm = new GameDetailsVm
        {
            Game = game,
            Reviews = reviews,
            CanPostReview = User.Identity?.IsAuthenticated == true,
            NewReview = new Contracts.Dtos.Review.ReviewCreateDto { GameId = id }
        };
        ViewBag.CurrentGamerId = me;

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(GameDetailsVm vm)
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToAction(nameof(Details), new { id = vm.NewReview.GameId });

        // pull GamerId from cookie claims set at login
        var gamerIdClaim = User.Claims.FirstOrDefault(c => c.Type == "GamerId")?.Value;
        if (string.IsNullOrEmpty(gamerIdClaim))
            return RedirectToAction(nameof(Details), new { id = vm.NewReview.GameId });

        vm.NewReview.GamerId = int.Parse(gamerIdClaim);

        // server also validates; just skip empty titles/bodies locally
        if (vm.NewReview.Rating < 1 || vm.NewReview.Rating > 5)
            vm.NewReview.Rating = 5;

        await _reviews.CreateAsync(vm.NewReview);
        return RedirectToAction(nameof(Details), new { id = vm.NewReview.GameId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveReview(int id, int gameId)
    {
        await _reviews.ApproveAsync(id);
        TempData["Msg"] = "Review approved.";
        return RedirectToAction(nameof(Details), new { id = gameId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UnapproveReview(int id, int gameId)
    {
        await _reviews.UnapproveAsync(id);
        TempData["Msg"] = "Review unapproved.";
        return RedirectToAction(nameof(Details), new { id = gameId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id, int gameId)
    {
        await _reviews.DeleteAsync(id);
        TempData["Msg"] = "Review deleted.";
        return RedirectToAction(nameof(Details), new { id = gameId });
    }

    [HttpGet]
    public async Task<IActionResult> EditReview(int id, int gameId)
    {
        var review = await _reviews.GetByIdAsync(id, privileged: true);
        if (review == null) return NotFound();

        var isAdmin = User.IsInRole("Admin");
        var myIdStr = User.Claims.FirstOrDefault(c => c.Type == "GamerId")?.Value;
        var myId = string.IsNullOrEmpty(myIdStr) ? (int?)null : int.Parse(myIdStr);

        if (!isAdmin && (myId == null || review.GamerId != myId))
            return Forbid();

        ViewBag.GameId = gameId;
        ViewBag.ReviewId = id;

        var vm = new ReviewUpdateDto
        {
            Title = review.Title,
            Body = review.Body,
            Rating = review.Rating
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditReview(int id, int gameId, ReviewUpdateDto dto)
    {
        var review = await _reviews.GetByIdAsync(id, privileged: true);
        if (review == null) return NotFound();

        var isAdmin = User.IsInRole("Admin");
        var myIdStr = User.Claims.FirstOrDefault(c => c.Type == "GamerId")?.Value;
        var myId = string.IsNullOrEmpty(myIdStr) ? (int?)null : int.Parse(myIdStr);

        if (!isAdmin && (myId == null || review.GamerId != myId))
            return Forbid();

        if (dto.Rating < 1 || dto.Rating > 5) dto.Rating = 5;

        var ok = await _reviews.UpdateAsync(id, dto);
        TempData["Msg"] = ok ? "Review updated." : "Failed to update review.";
        return RedirectToAction(nameof(Details), new { id = gameId });
    }

    [HttpGet]
    public async Task<IActionResult> ListPartial(
    string? q, int? gameTypeId, int? genreId,
    int page = 1, int size = 10, string? sort = "name")
    {
        var result = await _games.GetAsync(q, gameTypeId, genreId, page, size, sort);

        ViewBag.Q = q; ViewBag.Sort = sort;
        ViewBag.SelType = gameTypeId; ViewBag.SelGenre = genreId;
        ViewBag.Total = result.TotalCount; ViewBag.Page = result.Page; ViewBag.Size = result.Size;

        return PartialView("_GamesList", result);
    }


}
