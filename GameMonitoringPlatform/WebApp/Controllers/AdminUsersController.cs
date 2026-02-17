using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services.ApiClients;

[Authorize(Roles = "Admin")]
public class AdminUsersController : Controller
{
    private readonly IUsersApiClient _users;
    public AdminUsersController(IUsersApiClient users) => _users = users;

    public async Task<IActionResult> Index(string? q, int page = 1, int size = 10)
    {
        var data = await _users.GetUsersAsync(q, page, size);
        if (data == null)
        {
            data = new Contracts.Dtos.Common.PagedResult<Contracts.Dtos.Admin.AdminUserListItemDto>
            {
                Page = page,
                Size = size,
                TotalCount = 0,
                Items = new List<Contracts.Dtos.Admin.AdminUserListItemDto>()
            };
        }
        ViewBag.Q = q;
        return View(data);
    }

    public async Task<IActionResult> Reviews(int id)
    {
        var list = await _users.GetUserReviewsAsync(id, 100);
        ViewBag.UserId = id;
        return View(list);
    }
}
