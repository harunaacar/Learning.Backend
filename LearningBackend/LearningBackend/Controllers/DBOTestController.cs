using LearningBackend.Service;
using Microsoft.AspNetCore.Mvc;

namespace LearningBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DBOTestController : ControllerBase
    {
        private readonly IDBOTestService _dboService;

        public DBOTestController(IDBOTestService dboService)
        {
            _dboService = dboService;
        }

        [HttpGet]
        public IActionResult Test()
        {
            var result = _dboService.TestConnection();
            return Ok(result);
        }
    }
}