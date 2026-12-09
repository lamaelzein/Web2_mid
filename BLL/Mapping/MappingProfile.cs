using AutoMapper;
using UMS.BLL.Dto;
using UMS.DAL.Models;

namespace UMS.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegistrationRequestDto, Registration>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Student, o => o.Ignore())
                .ForMember(d => d.Course, o => o.Ignore())
                .ForMember(d => d.Semester, o => o.Ignore());

            CreateMap<Registration, RegistrationResponseDto>()
                .ForMember(d => d.StudentName,
                    o => o.MapFrom(s => s.Student.Fname + " " + s.Student.Lname))
                .ForMember(d => d.CourseName,
                    o => o.MapFrom(s => s.Course.Name))
                .ForMember(d => d.SemesterName,
                    o => o.MapFrom(s => s.Semester.Name));
        }
    }
}