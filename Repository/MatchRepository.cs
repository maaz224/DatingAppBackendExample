using DatingBackend.Data;
using DatingBackend.DTOs;
using DatingBackend.Helpers;
using DatingBackend.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace DatingBackend.Repository
{
    public class MatchRepository : IMatchRepository
    {
        private readonly AppDbContext _context;
        public MatchRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> CheckIfMatchedAsync(int userId1, int userId2)
        {
            var like1Exists = await _context.UsersLikes
                .AnyAsync(ul => ul.LikerUserId == userId1 && ul.LikedUserId == userId2);

            var like2Exists = await _context.UsersLikes
                .AnyAsync(ul => ul.LikerUserId == userId2 && ul.LikedUserId == userId1);

            return like1Exists && like2Exists;
        }

        public async Task<IEnumerable<MatchResponseDto>> CreateMatchAsync(int likerUserId, int likedUserId)
        {
            var matchExists = await _context.UsersLikes.AnyAsync(ul => ul.LikerUserId == likedUserId && ul.LikedUserId == likerUserId);

            if (matchExists)
            {
                // Check if match already exists to avoid duplicates
                var existingMatch = await _context.Match
                    .FirstOrDefaultAsync(m =>
                        (m.User1Id == likerUserId && m.User2Id == likedUserId) ||
                        (m.User1Id == likedUserId && m.User2Id == likerUserId));

                if (existingMatch == null)
                {
                    // Create new match - always store lower ID as User1Id for consistency
                    var user1Id = Math.Min(likerUserId, likedUserId);
                    var user2Id = Math.Max(likerUserId, likedUserId);

                    var match = new Match
                    {
                        User1Id = user1Id,
                        User2Id = user2Id,
                        MatchedAt = DateTime.UtcNow
                    };

                    _context.Match.Add(match);
                    await _context.SaveChangesAsync();
                }

                // Return all matches for the user who sent the like AS DTOs
                return await GetMatchesAsync(likerUserId);
            }

            // If no mutual like, return empty list (no match created)
            return new List<MatchResponseDto>();
        }

        public async Task<IEnumerable<UserLike>> GetLikeAsync(int likedUserId)
        {
            return await _context.UsersLikes
                .Where(ul => ul.LikedUserId == likedUserId)
                .Include(ul => ul.LikerUser)
                .ToListAsync();
        }
        public async Task<IEnumerable<MatchResponseDto>> GetMatchesAsync(int userId)
        {
            return await _context.Match
                .Where(m => m.User1Id == userId || m.User2Id == userId)
                .OrderByDescending(m => m.MatchedAt)
                .Select(m => new MatchResponseDto
                {
                    Id = m.Id,
                    User1Id = m.User1Id,
                    User2Id = m.User2Id,
                    MatchedAt = m.MatchedAt,
                    OtherUserId = m.User1Id == userId ? m.User2Id : m.User1Id,
                    OtherUserName = m.User1Id == userId ?
                        m.User2.FirstName + " " + m.User2.LastName :
                        m.User1.FirstName + " " + m.User1.LastName,
                    OtherUserImage = m.User1Id == userId ? m.User2.ImagePath : m.User1.ImagePath,
                    OtherUserAge = (int)(m.User1Id == userId ? m.User2.Age : m.User1.Age),
                    OtherUserBio = m.User1Id == userId ? m.User2.Bio : m.User1.Bio,
                    LastMessage = m.Messages
                        .OrderByDescending(msg => msg.SentAt)
                        .Select(msg => msg.MessageContent)
                        .FirstOrDefault(),
                    LastMessageTime = m.Messages
                        .OrderByDescending(msg => msg.SentAt)
                        .Select(msg => msg.SentAt)
                        .FirstOrDefault(),
                    UnreadMessageCount = m.Messages
                        .Count(msg => msg.ReceiverId == userId && !msg.IsRead)
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<PotentialMatchDto>> GetPotentialMatchesAsync(int currentUserId, double maxDistanceKm = 50, int maxResults = 20)
        {
            // Get current user's location
            var currentUser = await _context.Users.FindAsync(currentUserId);
            if (currentUser == null)
                return new List<PotentialMatchDto>();

            // Get users that current user has already liked/disliked
            var likedUserIds = await _context.UsersLikes
                .Where(ul => ul.LikerUserId == currentUserId)
                .Select(ul => ul.LikedUserId)
                .ToListAsync();

            // Get all potential matches with projection to DTO
            var potentialMatches = await _context.Users
                .Where(u => u.Id != currentUserId && !likedUserIds.Contains(u.Id))
                .Select(u => new PotentialMatchDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    UserName = u.UserName,
                    Age = (int)u.Age,
                    Bio = u.Bio,
                    Interest = u.interest,
                    Latitude = u.Latitude,
                    Longitude = u.Longitude,
                    ImagePath = u.ImagePath,
                    DistanceKm = LocationHelper.CalculateDistance(
                        currentUser.Latitude, currentUser.Longitude,
                        u.Latitude, u.Longitude
                    )
                })
                .ToListAsync();

            // Filter by distance and return
            return potentialMatches
                .Where(pm => pm.DistanceKm <= maxDistanceKm)
                .OrderBy(pm => pm.DistanceKm) // Show closest first
                .Take(maxResults)
                .ToList();
        }

        public async Task<bool> HasUserLikedAsync(int likerUserId, int likedUserId)
        {
            return await _context.UsersLikes
                .AnyAsync(ul => ul.LikerUserId == likerUserId && ul.LikedUserId == likedUserId);
        }

        public async Task<UserLike> SendLikeAsync(int likerUserId, int likedUserId)
        {
            var userLike = new UserLike
            {
                LikerUserId = likerUserId,
                LikedUserId = likedUserId,
                LikedAt = DateTime.UtcNow
            };
            _context.UsersLikes.Add(userLike);
            await _context.SaveChangesAsync();
            await CreateMatchAsync(likerUserId, likedUserId);
            return userLike;
        }

        public async Task<bool> UnmatchAsync(int userId1, int userId2)
        {
            // Find the match
            var match = await _context.Match
                .FirstOrDefaultAsync(m =>
                    (m.User1Id == userId1 && m.User2Id == userId2) ||
                    (m.User1Id == userId2 && m.User2Id == userId1));

            if (match != null)
            {
                _context.Match.Remove(match);

                // Also remove the likes between these users
                var likes = await _context.UsersLikes
                    .Where(ul =>
                        (ul.LikerUserId == userId1 && ul.LikedUserId == userId2) ||
                        (ul.LikerUserId == userId2 && ul.LikedUserId == userId1))
                    .ToListAsync();

                _context.UsersLikes.RemoveRange(likes);

                await _context.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}