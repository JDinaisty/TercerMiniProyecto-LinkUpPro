using AutoMapper;
using Application.ViewModels;
using Application.DTOs.User;

namespace Application.Mappings.DtosAndViewMoldels
{
    public class UserProfileMapping : Profile
    {
        public UserProfileMapping()
        {
            CreateMap<UserDto, UserProfileVM>()
                // Convertimos el Id de Guid a string de forma explícita
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))

                // Convertimos la propiedad Role (string) a Roles (List<string>)
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src =>
                    string.IsNullOrWhiteSpace(src.Role)
                        ? new List<string>()
                        : new List<string> { src.Role }))
            .ReverseMap();
        }
    }
}
