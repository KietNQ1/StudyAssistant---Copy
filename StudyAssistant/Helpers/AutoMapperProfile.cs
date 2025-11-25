using BE.DTOs.User;
using BE.Models;
using AutoMapper;
using BE.DTOs.Courses;
namespace BE.Helpers
{
    public class AutoMapperProfile : Profile    
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserResponseDto>();
            CreateMap<UserCreateDto, User>();
            CreateMap<UserUpdateDto, User>();
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.AuthorName,
                    opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.AuthorAvatarUrl,
                    opt => opt.MapFrom(src => src.User.AvatarUrl));
        }
    }
}
