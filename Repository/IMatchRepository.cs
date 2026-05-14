using System.Reflection.PortableExecutable;
using DatingBackend.DTOs;
using DatingBackend.Models;
using Microsoft.OpenApi.Models;

namespace DatingBackend.Repository
{
    public interface IMatchRepository
    {
        Task<bool> CheckIfMatchedAsync(int userId1, int userId2);
        Task<IEnumerable<MatchResponseDto>> CreateMatchAsync(int likerUserId, int likedUserId);
        Task<IEnumerable<UserLike>> GetLikeAsync(int likedUserId);
        Task<IEnumerable<MatchResponseDto>> GetMatchesAsync(int userId);
        Task<UserLike> SendLikeAsync(int likerUserId, int likedUserId);
        Task<bool> UnmatchAsync(int userId1, int userId2);
        Task<bool> HasUserLikedAsync(int likerUserId, int likedUserId);
        Task<IEnumerable<PotentialMatchDto>> GetPotentialMatchesAsync(int currentUserId, double maxDistanceKm = 50, int maxResults = 20);
    }
}
