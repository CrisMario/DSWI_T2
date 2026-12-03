using AutoMapper;
using DSWI_T2.Dtos;
using DSWI_T2.Models;
using DSWI_T2.Repositories;

namespace DSWI_T2.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository studentRepository;
        private readonly IMapper mapper;

        public StudentService(IStudentRepository studentRepository, IMapper mapper)
        {
            this.studentRepository = studentRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudents()
        {
            var students = await studentRepository.GetStudents();
            return mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<StudentDto?> GetStudentById(int id)
        {
            var student = await studentRepository.GetStudentById(id);
            if (student == null)
                return null;
            return mapper.Map<StudentDto>(student);
        }

        public async Task<StudentDto> RegistrarStudent(StudentRegistroDto dto)
        {
            var student = mapper.Map<Student>(dto);
            var studentCreado = await studentRepository.RegistrarStudent(student, dto.CourseIds);
            var studentConCursos = await studentRepository.GetStudentById(studentCreado.Id);
            return mapper.Map<StudentDto>(studentConCursos);
        }
    }
}
