using DatingBackend.DTOs;
using DatingBackend.Models;
using DatingBackend.Repository;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;


namespace DatingBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUsersRepository _usersRepository;

        public UsersController(IUsersRepository usersRepository)
        {
            _usersRepository = usersRepository;
        }
        [HttpPost("add")]
        public async Task <ActionResult<Users>> AddUserAsync(CreateUserDto createUserDto)
        {
            var user = new Users
            {
                FirstName = createUserDto.FirstName,
                LastName = createUserDto.LastName,
                Email = createUserDto.Email,
                Password = createUserDto.Password, // TODO: Hash this password!
                UserName = createUserDto.UserName,
                Age = createUserDto.Age,
                Bio = createUserDto.Bio,
                interest = createUserDto.interest,
                Latitude = createUserDto.Latitude,
                Longitude = createUserDto.Longitude,
                ImagePath = createUserDto.ImagePath,
                Verified = createUserDto.Verified
                // Navigation properties are NOT set here
            };
            await _usersRepository.CreateUsersAsync(user);
            return Ok(user); 
        }
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<Users>>> GetAllUsersAsync()
        {
            var users = await _usersRepository.GetAllUsersAsync();
            return Ok(users);
        }
        [HttpGet("by{id}")]
        public async Task <ActionResult<Users>> GetUserbyIdAsync(int id)
        {
            var user = await _usersRepository.GetuserbyId(id);
            if (user == null)
            {
                return BadRequest(); 
            }
            return Ok(user);
        }
        [HttpPut("update{id}")]
        public async Task <ActionResult<Users>> UpdateUserProfileAsync(int id, Users user)
        {
            if (id != user.Id)
            {
                return BadRequest("ID mismatch");
            }

            await _usersRepository.UpdateUsersAsync(user);
            return Ok(user);
        }
        [HttpGet("nearby")]
        public async Task<ActionResult<IEnumerable<Users>>> GetNearbyUsersAsync(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double radiusKm = 10.0) // Default 10km radius
        {
            var nearbyUsers = await _usersRepository.GetNearbyUsersAsync(latitude, longitude, radiusKm);
            return Ok(nearbyUsers);
        }
    }
}
