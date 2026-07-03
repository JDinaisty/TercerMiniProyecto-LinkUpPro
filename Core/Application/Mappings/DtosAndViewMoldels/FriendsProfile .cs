using AutoMapper;
using Domain.Entities;
using Shared.DTOs;
using Application.ViewModels;
using System;

namespace Application.Mappings
{
    public class FriendsProfile : Profile
    {
        public FriendsProfile()
        {
            // =========================================================================
            // 1. ENTIDAD -> DTO DE LECTURA
            // =========================================================================
            // Como FriendReadDto es un record posicional sin constructor vacío,
            // utilizamos ConstructUsing para instanciarlo con seguridad.
            CreateMap<Friendship, FriendReadDto>()
                .ConstructUsing(src => new FriendReadDto(
                    src.Id,
                    src.FriendId,       // Por defecto mapeamos el FriendId de la entidad
                    string.Empty,       // El nombre completo se resolverá dinámicamente en el servicio
                    string.Empty,       // El nombre de usuario se resolverá dinámicamente en el servicio
                    null,               // La foto de perfil se resolverá dinámicamente en el servicio
                    0                   // Los amigos en común se calcularán en el servicio
                ));


            // =========================================================================
            // 2. DTOS DE LECTURA -> VIEWMODELS
            // =========================================================================

            // Mapeo desde el DTO del Servicio de Amigos hacia el Item individual de la lista/dropdown
            CreateMap<FriendProfileReadDto, FriendItemVM>()
                .ForMember(dest => dest.FriendId, opt => opt.MapFrom(src => src.id.ToString()))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePicturePath))
                .ForMember(dest => dest.CommonFriendsCount, opt => opt.MapFrom(src => src.CommonFriendsCount));
        }
    }
}
