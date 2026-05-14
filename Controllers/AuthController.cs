using DatingBackend.Dtos;
using DatingBackend.DTOs;
using DatingBackend.Helpers;
using DatingBackend.Models;
using Microsoft.AspNetCore.Mvc;

namespace DatingBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<Users>> Register(CreateUserDto userDto)
        {
            try
            {
                var user = await _authService.RegisterAsync(userDto);
                return Ok(user); // Returns your existing Users object
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<Users>> Login(UserForLoginDto loginDto)
        {
            var user = await _authService.LoginAsync(loginDto.Email, loginDto.Password);
            if (user == null)
                return Unauthorized("Invalid email or password");

            return Ok(user); // Returns your existing Users object
        }
    }
}