using Contracts.Dtos.Admin;
using Contracts.Dtos.Common;
using Contracts.Dtos.User;

namespace WebApp.Services.ApiClients
{
    public interface IUsersApiClient
    {
        Task<UserProfileDto?> GetMeAsync(int userId);
        Task<bool> UpdateMeAsync(int userId, UserProfileUpdateDto dto);
        Task<PagedResult<AdminUserListItemDto>?> GetUsersAsync(string? q, int page, int size);
        Task<List<AdminUserReviewItemDto>> GetUserReviewsAsync(int userId, int n = 50);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto);
    }
}
