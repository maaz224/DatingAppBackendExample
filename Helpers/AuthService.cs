using DatingBackend.Data;
using DatingBackend.DTOs;
using DatingBackend.Models;
using Microsoft.AspNetCore.Identity;

namespace DatingBackend.Helpers
{
    public class AuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AppDbContext _context;

        public AuthService(UserManager<AppUser> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<Users> RegisterAsync(CreateUserDto userDto)
        {
            // 1. Create Identity user (handles secure password hashing)
            var appUser = new AppUser
            {
                UserName = userDto.Email,
                Email = userDto.Email
            };

            var result = await _userManager.CreateAsync(appUser, userDto.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

            // 2. Create your custom user profile (your existing Users model)
            var userProfile = new Users
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                UserName = userDto.UserName,
                Age = userDto.Age,
                Bio = userDto.Bio,
                interest = userDto.interest,
                Latitude = userDto.Latitude,
                Longitude = userDto.Longitude,
                ImagePath = userDto.ImagePath,
                Verified = userDto.Verified
            };

            _context.Users.Add(userProfile);
            await _context.SaveChangesAsync();

            // 3. Link them together
            appUser.UserProfileId = userProfile.Id;
            await _userManager.UpdateAsync(appUser);

            return userProfile;
        }

        public async Task<Users?> LoginAsync(string email, string password)
        {
            // 1. Identity handles authentication
            var appUser = await _userManager.FindByEmailAsync(email);
            if (appUser == null) return null;

            var isValid = await _userManager.CheckPasswordAsync(appUser, password);
            if (!isValid) return null;

            // 2. Return your custom user profile
            return await _context.Users.FindAsync(appUser.UserProfileId);
        }
    }
}
