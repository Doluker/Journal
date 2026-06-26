using AutoMapper;
using JournalDTO.DTOs.Attendance;
using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Grades;
using JournalDTO.DTOs.Lessons;
using JournalDTO.DTOs.Users;
using System.Runtime.InteropServices;

namespace JournalApi.Services
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<LessonType, LessonTypeDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Speciality, SpecialityDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Subject, SubjectDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Group, GroupDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Grade, GradeDTO>()
                .ForMember(dest => dest.Grade, opt => opt.MapFrom(src => src.Value))
                .ReverseMap()
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Grade));
            CreateMap<Attendance, AttendanceDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Attendance, MarkAttendanceDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<StudentGrade, StudentGradeDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<StudentGrade, CreateGradeDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<StudentGrade, MonthlyGradeDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Lesson, LessonDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Lesson, CreateLessonDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Lesson, UpdateLessonDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Employee, AdminProfileDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Employee, TeacherProfileDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Employee, CuratorProfileDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Student, StudentProfileDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Student, RegisterRequestDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore()).ForMember(dest => dest.Password, opt => opt.Ignore());
            CreateMap<Employee, RegisterRequestDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore()).ForMember(dest => dest.Password, opt => opt.Ignore());
            CreateMap<Student, BaseProfileDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<Employee, BaseProfileDTO>().ReverseMap().ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
