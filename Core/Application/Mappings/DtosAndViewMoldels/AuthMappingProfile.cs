using Application.DTOs.User;
using Application.ViewModels;
using AutoMapper;

namespace Application.Mappings
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            // Mapeo bidireccional (LoginVM <-> LoginDto)
            CreateMap<LoginVM, LoginDto>()
                // Indicamos la regla para el nombre de usuario (Username -> UserName)
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username))
                // AutoMapper convierte automáticamente bool? a bool de forma segura
                .ForMember(dest => dest.keepSecionActive, opt => opt.MapFrom(src => src.keepSecionActive));

            CreateMap<LoginDto, LoginVM>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.UserName));
        }
    }
}
