using Microsoft.AspNetCore.Mvc;
using UESAN.SHOPPING.CORE.core.DTOs;
using UESAN.SHOPPING.CORE.core.Interfaces;
namespace ESAN.Shopping.API.Controllers
{
    public record SignInRequest(string Email, string Password);

    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Signup([FromBody] UserCreateDTO user)
        {
            var id = await _userService.Signup(user);
            return Ok(new { Id = id });
        }

        [HttpPost("SignIn")]
        public async Task<IActionResult> SignIn([FromBody] SignInRequest request)
        {
            var user = await _userService.SignIn(request.Email, request.Password);
            if (user == null)
                return Unauthorized();
            return Ok(user);
        }
    }
}
