using AutoMapper;
using DSWI_T2.Dtos;
using DSWI_T2.Models;

namespace DSWI_T2.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Course, CourseDto>().ReverseMap();

            CreateMap<StudentRegistroDto, Student>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.StudentCourses, opt => opt.Ignore());

            CreateMap<Student, StudentDto>()
                .ForMember(dest => dest.Courses,
                opt => opt.MapFrom(src => src.StudentCourses.Select(sc => sc.Course)));
        }
    }
}
