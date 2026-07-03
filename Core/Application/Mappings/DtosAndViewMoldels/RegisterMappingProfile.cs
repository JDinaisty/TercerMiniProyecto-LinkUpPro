using Shared.DTOs.User;
using Application.ViewModels;
using AutoMapper;
using System.Linq;
using System.Collections.Generic;

namespace Application.Mappings
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // Mapeo de ViewModel a DTO
            CreateMap<RegisterVM, SaveUserDto>()
                // Se toma el primer rol de la lista. Si es null o está vacía, se asigna "User".
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src =>
                    (src.Roles != null && src.Roles.Any()) ? src.Roles.First() : "User"))

                // Se ignora la ruta de la foto porque la seteas manualmente en el controlador.
                .ForMember(dest => dest.ProfilePicturePath, opt => opt.Ignore());

            // Nota: 'Password' se mapea por defecto al tener el mismo nombre en ambas clases.
            // 'ConfirmPassword' se ignora automáticamente porque no existe en SaveUserDto.

            // Mapeo inverso (de DTO a ViewModel) por si necesitas devolver el modelo a la vista
            CreateMap<SaveUserDto, RegisterVM>()
                .ForMember(dest => dest.File, opt => opt.Ignore())
                .ForMember(dest => dest.EmailConfirmed, opt => opt.Ignore())
                .ForMember(dest => dest.ConfirmPassword, opt => opt.Ignore()) // Lo ignoramos de regreso
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => new List<string> { src.Role }));
        }
    }
}