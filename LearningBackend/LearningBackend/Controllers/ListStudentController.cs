using LearningBackend.Models;
using LearningBackend.Service;
using Microsoft.AspNetCore.Mvc;

namespace LearningBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IListStudentService _listStudent;

        public StudentController(IListStudentService listStudent)
        {
            _listStudent = listStudent;
        }

        [HttpGet("getStudent")]
        public IActionResult GetStudents()
        {
            var students = _listStudent.GetStudents();
            return Ok(students);
        }

        [HttpPost("addStudent")]
        public IActionResult AddStudent(Student student)
        {
            var result = _listStudent.AddStudent(student);
            return Ok(result);
        }
    }
}
