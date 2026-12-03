using DSWI_T2.Dtos;
using DSWI_T2.Services;
using Microsoft.AspNetCore.Mvc;

namespace DSWI_T2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _studentService.GetAllStudents();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _studentService.GetStudentById(id);
            if (student == null)
                return NotFound(new { mensaje = "Estudiante no encontrado" });
            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> RegistrarStudent(StudentRegistroDto dto)
        {
            try
            {
                var studentCreado = await _studentService.RegistrarStudent(dto);
                return CreatedAtAction(nameof(GetStudentById),
                    new { id = studentCreado.Id },
                    studentCreado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
