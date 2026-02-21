using LearningBackend.Models;
using LearningBackend.Service;
using Microsoft.AspNetCore.Mvc;

namespace LearningBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListCarController : ControllerBase
    {
        private readonly IListCarService _listCarService;

        public ListCarController(IListCarService listCarService)
        {
            _listCarService = listCarService;
        }



        [HttpGet]
        public IActionResult FilterCars(CarFilterParameter param)
        {
            var result = _listCarService.FilterCars(param);
            return Ok(result);
        }

    }
}
