using Shared.DTOs.User;
using Application.ViewModels;
using AutoMapper;
using System.Linq;
using System.Collections.Generic;
using Application.DTOs.User;
using Application.ViewModels.AuthVMs;

namespace Application.Mappings
{
    public class UpdateUserProfile : Profile
    {
        public UpdateUserProfile()
        {
            // Mapeo de ViewModel a DTO
            CreateMap<UpdateVM, UpdateUserDto>()
                // Se toma el primer rol de la lista. Si es null o está vacía, se asigna "User".
                .ForMember(dest => dest.Role, opt => opt.Ignore())

                // Se ignora la ruta de la foto porque la seteas manualmente en el controlador.
                .ForMember(dest => dest.ProfilePicturePath, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}