using DatingBackend.Dtos;
using DatingBackend.DTOs;
using DatingBackend.Models;

namespace DatingBackend.Repository
{
    public interface IUsersRepository
    {
        Task CreateUsersAsync(Users user);
        Task UpdateUsersAsync(Users user);
        Task DeleteUsersAsync(int id);
        Task<IEnumerable<Users>> GetAllUsersAsync();
        Task<Users?> GetuserbyId(int id);
        Task<IEnumerable<Users>> GetNearbyUsersAsync(double latitude, double longitude, double radiusKm);
    }
}
