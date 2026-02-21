using LearningBackend.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearningBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ITestService _testService;

        public TestController(ITestService testService)
        {
            _testService = testService;
        }

        [HttpGet("attırma")]
        public IActionResult Att(int count)
        {
            var result = _testService.Attır(count);
            return Ok(result);
        }
        [HttpGet("change-text")]
        public IActionResult ChangeText(string text)
        {
            var result = _testService.ChangeText(text);
            return Ok(result);
        }
        [HttpPost("getSpecResponce")]
        public IActionResult GetSpecResponce(UserSpec spec)
        {
            var result = _testService.GetSpecResponce(spec);
            return Ok(result);
        }
        [HttpPost("buy-car")]

        public IActionResult Buy(Cars car)
        {
            var result = _testService.BuyCar(car);
            return Ok(result);
        }
    }
}
