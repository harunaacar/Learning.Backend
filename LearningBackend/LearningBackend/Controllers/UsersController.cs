using LearningBackend.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearningBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public IActionResult AddUser(User user)
        {
            var result = _userService.AddUser(user);
            return Ok(result);
        }
    }
}