using LearningBackend.Models;

namespace LearningBackend.Service
{
    public class ListStudentService : IListStudentService
    {
        public List<Student> students =

        [
            new Student { Name = "Harun", StudentSurname = "Acar", Age = 23, StudentId = 200704020 },
            new Student { Name = "İlayda", StudentSurname = "Gürocak", Age = 24, StudentId = 200704023 },
            new Student { Name = "Cem", StudentSurname = "Badur", Age = 25, StudentId = 200704021 }
        ];

        public StudentResponse AddStudent(Student student)
        {
            students.Add(student);

            return new StudentResponse
            {
                Student = students,
                ResponseMessage = "Öğrenci başarıyla eklendi"
            };
        }

        public List<Student> GetStudents()
        {
            return students;
        }
    }
}
