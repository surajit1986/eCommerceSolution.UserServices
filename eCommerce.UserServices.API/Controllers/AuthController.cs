using eCommerce.UserServices.Core.DTO;
using eCommerce.UserServices.Core.ServiceContracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using LoginRequest = eCommerce.UserServices.Core.DTO.LoginRequest;

namespace eCommerce.UserServices.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        public AuthController(IUserService UserService)
        {
            _userService = UserService;
        }
       
        [HttpPost("register")]
        public async Task<IActionResult?> Register(RegistrationRequest request)
        {
            if (request == null) {
                return BadRequest("Invalid regitration request");
            }

            var authResponse = await _userService.RegistrationAsync(request);
            if (authResponse == null || authResponse.IsSuccess == false) { 
                return BadRequest("Unable to register user");
            }
            return Ok(authResponse);

        }

        [HttpGet("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (request == null)
            {
                return BadRequest("Invalid login request");
            }

            var authResponse = await _userService.LoginAsync(request);
            if (authResponse == null || authResponse.IsSuccess == false)
            {
                return Unauthorized("invalid user");
            }
            return Ok(authResponse);

        }
    }
}
