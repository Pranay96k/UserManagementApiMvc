using Microsoft.AspNetCore.Mvc;
using UserManagementApiMvc.DataAccess;
using UserManagementApiMvc.Models;

namespace UserManagementApiMvc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserApiController : ControllerBase
    {
        private readonly UserRepository _userRepository;

        public UserApiController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("GetUser")]
        public IActionResult GetUser([FromBody] ApiRequestModel request)
        {
            if (request == null || string.IsNullOrEmpty(request.Username))
                return BadRequest(new { message = "Username is required" });

            var user = _userRepository.GetUserByUsername(request.Username);

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }
    }
}
