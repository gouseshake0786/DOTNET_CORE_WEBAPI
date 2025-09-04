using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using WEBAPI_DEMO.Models;
using WEBAPI_DEMO.Repository;

namespace WEBAPI_DEMO.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : Controller
    {
        [HttpGet]
        public ActionResult<IEnumerable<StudentDTO>> GetAll()
        {
            var students = new List<StudentDTO>();
            foreach(var student in StudentRepository.students)
            {
                students.Add(new StudentDTO
                {
                    Id = student.Id,
                    Name = student.Name,
                    Age = student.Age,
                    Grade = student.Grade
                });
            }
            return Ok(students);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(404)]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = StudentRepository.students.Where(student => student.Id == id).FirstOrDefault();
            if(student == null)
            {
                return NotFound($"Student with Id : {id} not found.");
            }
            return Ok(student);
        }

        [HttpGet("{name:alpha}")]
        public IActionResult GetStudentByName(string name)
        {
            var student = StudentRepository.students.Where(student => student.Name == name).FirstOrDefault();
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpDelete("{id}",Name = "DeleteStudentById")]
        public bool DeleteStudentById(int id)
        {
            var student = StudentRepository.students.Where(student => student.Id == id).FirstOrDefault();
            if (student != null)
            {
                StudentRepository.students.Remove(student);
                return true;
            }
            return false;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public ActionResult<StudentDTO> CreateStudent([FromBody] StudentDTO studentDTO)
        {

            if (studentDTO == null)
            {
                return BadRequest();
            }
            int newId = StudentRepository.students.Max(s => s.Id) + 1;
            var student = new Student
            {
                Id = newId,
                Name = studentDTO.Name,
                Age = studentDTO.Age,
                Grade = studentDTO.Grade
            };
            StudentRepository.students.Add(student);
            studentDTO.Id = student.Id;

            var response = new
            {
                Message = "New student record created successfully",
                Data = studentDTO
            };

            // Status code 201
            return CreatedAtAction("GetStudentById", new { id = studentDTO.Id }, response);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public ActionResult UpdateStudent([FromBody] StudentDTO studentDTO)
        {

            if (studentDTO == null)
            {
                return BadRequest();
            }
            var existingStudent = StudentRepository.students.Where(student =>student.Id == studentDTO.Id).FirstOrDefault();
            if (existingStudent == null)
                return NotFound($"Not records found to update the student details.");

            existingStudent.Name = studentDTO.Name;
            existingStudent.Age = studentDTO.Age;
            existingStudent.Grade = studentDTO.Grade;

            return NoContent();
        }
    }
}
