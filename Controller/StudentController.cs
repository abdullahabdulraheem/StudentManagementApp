using Microsoft.AspNetCore.Mvc;
using StudentManagementApp.Model;
using StudentManagementApp.Services.StudentServices;

namespace StudentManagementApp.Controller
{
    [ApiController]
    [Route("api/controller")]
    [Produces("application/json")]
    public class StudentController : ControllerBase
    {
        private readonly StudentCRUDServices _studentService;

        public StudentController(StudentCRUDServices studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("getstudents")]
        public async Task<ActionResult<IEnumerable<StudentModel>>> GetStudents()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return Ok(students);
        }

        [HttpGet("getstudent/{id}")]
        public async Task<ActionResult<StudentModel>> GetStudent(string id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound("Student not found.");
            }
            return Ok(student);
        }

        [HttpPost("createstudent")]
        public async Task<ActionResult<StudentModel>> CreateStudent(StudentModel student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdStudent = await _studentService.AddStudentAsync(student);
            return CreatedAtAction(nameof(GetStudent), new { id = createdStudent.Id }, createdStudent);
        }

        [HttpPut("updatestudent/{id}")]
        public async Task<IActionResult> UpdateStudent(string id, StudentModel student)
        {
            
            var result = await _studentService.UpdateStudentAsync(id, student);
            if (!result)
            {
                return NotFound("Student not found.");
            }
            return Ok(student);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteStudent(string id)
        {
            var result = await _studentService.DeleteStudentAsync(id);
            if (!result)
            {
                return NotFound("Student not found.");
            }
            return Ok("Student deleted successfully.");
        }
    }
}