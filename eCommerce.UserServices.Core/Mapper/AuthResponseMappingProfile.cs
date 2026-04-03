using AutoMapper;
using eCommerce.UserServices.Core.DTO;
using eCommerce.UserServices.Core.Entities;

namespace eCommerce.UserServices.Core.Mapper;

public class AuthResponseMappingProfile :Profile
{
    public AuthResponseMappingProfile()
    {
        CreateMap<ApplicationUser, AuthenticationResponse>()
            .ForMember(d => d.UserId, opt => opt.MapFrom(s => s.UserId))
            .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.UserName))
            .ForMember(d => d.Email, opt => opt.MapFrom(s => s.Email))
            .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender))
            .ForMember(d => d.Token, opt => opt.Ignore())
            .ForMember(d => d.IsSuccess, opt => opt.Ignore());
            

        CreateMap<RegistrationRequest, ApplicationUser>()
            .ForMember(d => d.UserId, opt => opt.Ignore())
            .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.UserName))
            .ForMember(d => d.Email, opt => opt.MapFrom(s => s.Email))
            .ForMember(d => d.Password, opt => opt.MapFrom(s => s.Password))
            .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender));



    }
}
