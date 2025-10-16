using Microsoft.AspNetCore.Mvc;
using Lab7.Models;

namespace Lab7.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private static List<Student> _students = new List<Student>
        {
            new Student
            {
                Id = 1,
                Name = "Nguyễn Văn A",
                Age = 20,
                Email = "nguyenvana@email.com",
                Class = "12A1"
            },
            new Student
            {
                Id = 2,
                Name = "Trần Thị B",
                Age = 19,
                Email = "tranthib@email.com",
                Class = "12A2"
            },
            new Student
            {
                Id = 3,
                Name = "Lê Văn C",
                Age = 21,
                Email = "levanc@email.com",
                Class = "12A3"
            }
        };

        private static int _nextId = 4;

        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            return Ok(_students);
        }

        [HttpGet("{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            
            if (student == null)
            {
                return NotFound($"Không tìm thấy học sinh với ID: {id}");
            }
            
            return Ok(student);
        }

        [HttpPost]
        public ActionResult<Student> AddStudent([FromBody] Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            student.Id = _nextId++;
            student.CreatedDate = DateTime.Now;
            _students.Add(student);

            return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
        }

        [HttpPut("{id}")]
        public ActionResult UpdateStudent(int id, [FromBody] Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingStudent = _students.FirstOrDefault(s => s.Id == id);
            
            if (existingStudent == null)
            {
                return NotFound($"Không tìm thấy học sinh với ID: {id}");
            }

            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
            existingStudent.Email = student.Email;
            existingStudent.Class = student.Class;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteStudent(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            
            if (student == null)
            {
                return NotFound($"Không tìm thấy học sinh với ID: {id}");
            }

            _students.Remove(student);
            return NoContent();
        }
    }
}
