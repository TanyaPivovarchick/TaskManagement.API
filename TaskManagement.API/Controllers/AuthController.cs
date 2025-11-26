using Microsoft.AspNetCore.Mvc;
using TaskManagement.API.DTOs;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController(IAuthService userService) : ControllerBase
    {
        private readonly IAuthService _userService = userService;

        [HttpPost(Name = "Register")]
        public async Task RegisterAsync([FromBody] RegisterUserDto registerUserDto)
        {
            await _userService.RegisterAsync(registerUserDto.Email, registerUserDto.Password);
        }
    }
}
