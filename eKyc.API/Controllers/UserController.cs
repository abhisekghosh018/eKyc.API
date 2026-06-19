using eKyc.API.DTOs;
using eKyc.API.Interface;
using Microsoft.AspNetCore.Mvc;

namespace eKyc.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _userService.GetAllUser();
            if (result.IsSuccess) return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateUser([FromBody] UserRequestDto dto)
        {
            if (!ModelState.IsValid) return BadRequest("User data is required.");

            var isUserExist = await _userService.IsUserExist(dto.Email);

            var result = await _userService.CreateUser(dto);

            if (result.IsSuccess) return Ok(result);

            return BadRequest(result);
        }
    }
}
