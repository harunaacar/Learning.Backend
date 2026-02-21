using LearningBackend.Models;

namespace LearningBackend.Service
{
    public interface IListStudentService
    {
        List<Student> GetStudents();
        StudentResponse AddStudent(Student student);
    }
}
