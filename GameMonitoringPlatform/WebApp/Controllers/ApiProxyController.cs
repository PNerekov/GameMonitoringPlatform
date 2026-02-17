using Contracts.Dtos.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApp.Services.ApiClients;

namespace WebApp.Controllers
{
    [Authorize]
    [Route("api/users/me")]
    public class ApiProxyController : Controller
    {
        private readonly IUsersApiClient _users;

        public ApiProxyController(IUsersApiClient users) => _users = users;

        private int? CurrentGamerId =>
            int.TryParse(User.Claims.FirstOrDefault(c => c.Type == "GamerId")?.Value, out var id) ? id : null;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var me = CurrentGamerId;
            if (me is null) return Unauthorized();

            var dto = await _users.GetMeAsync(me.Value);
            return dto is null ? StatusCode(502) : Ok(dto);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UserProfileUpdateDto dto)
        {
            var me = CurrentGamerId;
            if (me is null) return Unauthorized();

            var ok = await _users.UpdateMeAsync(me.Value, dto);
            return ok ? NoContent() : StatusCode(502);
        }
    }
}
