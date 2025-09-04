using WEBAPI_DEMO.Models;

namespace WEBAPI_DEMO.Repository
{
    public class StudentRepository
    {
        public static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Alice", Age = 20, Grade = "A" },
            new Student { Id = 2, Name = "Bob", Age = 22, Grade = "B" },
            new Student { Id = 3, Name = "Charlie", Age = 21, Grade = "C" }
        };
    }
}
