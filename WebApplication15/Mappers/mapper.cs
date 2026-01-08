using AutoMapper;
using WebApplication15.DTOs;
using WebApplication15.Model;

namespace WebApplication15.Mappers
{
    public class mapper : Profile
    {
        public mapper()
        {
            CreateMap<StudentDto, Student>()
                .ForMember(des => des.Name, opt => opt.MapFrom(x => x.FirstName))
                .ForMember(des => des.Email, op => op.MapFrom(x => x.EmailAddress))
                .ForMember(des => des.Phone, src => src.MapFrom(x => x.PhoneNumber))
                .ReverseMap();
        }
    }
}