using DSWI_T2.Dtos;

namespace DSWI_T2.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllStudents();
        Task<StudentDto?> GetStudentById(int id);
        Task<StudentDto> RegistrarStudent(StudentRegistroDto dto);
    }
}
