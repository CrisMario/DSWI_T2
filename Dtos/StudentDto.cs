namespace DSWI_T2.Dtos
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public string Email { get; set; } = null!;
        public List<CourseDto> Courses { get; set; } = new List<CourseDto>();
    }
}
