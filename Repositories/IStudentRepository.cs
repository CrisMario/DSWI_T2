using DSWI_T2.Models;

namespace DSWI_T2.Repositories
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetStudents();
        Task<Student?> GetStudentById(int id);
        Task<Student> RegistrarStudent(Student student, List<int> courseIds);
    }
}
