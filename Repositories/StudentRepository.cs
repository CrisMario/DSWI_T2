using DSWI_T2.Data;
using DSWI_T2.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _appDbContext;

        public StudentRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<Student>> GetStudents()
        {
            return await _appDbContext.Students
                .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
                .ToListAsync();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _appDbContext.Students
                .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Student> RegistrarStudent(Student student, List<int> courseIds)
        {
            using var transaction = await _appDbContext.Database
                .BeginTransactionAsync();
            try
            {
                var ids = courseIds.Distinct().ToList();
                var cursosEncontrados = await _appDbContext.Courses
                    .CountAsync(c => ids.Contains(c.Id));
                if (cursosEncontrados != ids.Count)
                    throw new Exception("Uno o más cursos seleccionados no existen");

                await _appDbContext.Students.AddAsync(student);
                await _appDbContext.SaveChangesAsync();

                foreach (var courseId in ids)
                {
                    StudentCourse asignacion = new StudentCourse();
                    asignacion.StudentId = student.Id;
                    asignacion.CourseId = courseId;
                    await _appDbContext.StudentCourses.AddAsync(asignacion);
                }
                await _appDbContext.SaveChangesAsync();

                await transaction.CommitAsync();
                return student;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _appDbContext.ChangeTracker.Clear();
                var detalle = ex.InnerException?.Message ?? ex.Message;
                throw new Exception("Error al registrar el estudiante: " + detalle);
            }
        }
    }
}
