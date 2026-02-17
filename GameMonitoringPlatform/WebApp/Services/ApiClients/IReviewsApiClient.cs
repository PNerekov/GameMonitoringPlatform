using System.Net.Http.Json;
using Contracts.Dtos.Review;

public interface IReviewsApiClient
{
    Task<List<ReviewListItemDto>> GetForGameAsync(int gameId, int n = 25, int? me = null, bool all = false);
    Task<ReviewListItemDto?> CreateAsync(ReviewCreateDto dto);
    Task<ReviewListItemDto?> GetByIdAsync(int id, bool privileged = false);
    Task<bool> ApproveAsync(int id);
    Task<bool> UpdateAsync(int id, ReviewUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> UnapproveAsync(int id);

}
