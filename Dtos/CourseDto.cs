namespace DSWI_T2.Dtos
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Credit { get; set; }
        public string? Description { get; set; }
    }
}
