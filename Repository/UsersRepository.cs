using DatingBackend.Data;
using DatingBackend.Models;
using DatingBackend.Helpers;
using Microsoft.EntityFrameworkCore;
using DatingBackend.Dtos;

namespace DatingBackend.Repository
{
    public class UsersRepository : IUsersRepository
    {
        private readonly AppDbContext _context;
        public UsersRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateUsersAsync(Users user)
        {

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync(); //always save 
        }

        public Task DeleteUsersAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Users>> GetAllUsersAsync()
        {

          return await _context.Users
           .Include(u => u.LikesGiven)
           .Include(u => u.LikesReceived)
           .Include(u => u.MatchesAsUser1)
           .Include(u => u.MatchesAsUser2)
            .ToListAsync();
        }

        public async Task UpdateUsersAsync(Users user)
        {
            _context.Users.Update(user); //will not do await here since update does have this functionality 
            await _context.SaveChangesAsync();
        }

        public async Task<Users?> GetuserbyId(int id)
        {

            return await _context.Users
        .Include(u => u.LikesGiven)
            .ThenInclude(lg => lg.LikedUser)  // Explicitly load LikedUser
        .Include(u => u.LikesReceived)
            .ThenInclude(lr => lr.LikerUser)  // Explicitly load LikerUser
         .Include(u => u.MatchesAsUser1)
         .Include(u => u.MatchesAsUser2)
         .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<IEnumerable<Users>> GetNearbyUsersAsync(double latitude, double longitude, double radiusKm)
        {
            var allUsers = await _context.Users.ToListAsync();

            return allUsers.Where(user =>
            {
                var distance = LocationHelper.CalculateDistance(
                    latitude, longitude,
                    user.Latitude, user.Longitude
                );
                return distance <= radiusKm;
            }).ToList();
        }

    }
}
