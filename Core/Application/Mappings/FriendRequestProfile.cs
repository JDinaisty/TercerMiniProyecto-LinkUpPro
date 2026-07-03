using AutoMapper;
using Domain.Entities;
using Shared.DTOs;
using Application.ViewModels;

namespace Application.Mappings
{
    public class FriendRequestProfile : Profile
    {
        public FriendRequestProfile()
        {
            CreateMap<FriendRequest, FriendRequestReadDto>()
                .ConstructUsing(src => new FriendRequestReadDto(
                    src.Id,
                    src.SenderId,
                    string.Empty, // Se llenará en el servicio
                    string.Empty, // Se llenará en el servicio
                    null,         // Se llenará en el servicio
                    src.ReceverId, // Ojo: Usa el nombre exacto de tu entidad (ReceverId)
                    string.Empty, // Se llenará en el servicio
                    string.Empty, // Se llenará en el servicio
                    null,         // Se llenará en el servicio
                    src.Status,
                    src.CreatedAt,
                    src.RespondedAt,
                    0
                ));


            // 2. DTO de Lectura a ViewModels (Para la vista Index)

            // Recibidas: El usuario actual es el receptor
            CreateMap<FriendRequestReadDto, ReceivedRequestVM>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.id.ToString()))
                .ForMember(dest => dest.SenderFullName, opt => opt.MapFrom(src => src.SenderFullName))
                .ForMember(dest => dest.SenderUserName, opt => opt.MapFrom(src => src.SenderUserName))
                .ForMember(dest => dest.SenderProfilePictureUrl, opt => opt.MapFrom(src => src.SenderProfilePictureUrl))
                .ForMember(dest => dest.CommonFriendsCount, opt => opt.MapFrom(src => src.CommonFriendsCount))
                .ForMember(dest => dest.DisplaySentDate, opt => opt.MapFrom(src => src.CreatedAt.ToString()));

            // Enviadas: El usuario actual es el emisor
            CreateMap<FriendRequestReadDto, SentRequestVM>()
                .ForMember(dest => dest.RequestId, opt => opt.MapFrom(src => src.id.ToString()))
                .ForMember(dest => dest.ReceiverFullName, opt => opt.MapFrom(src => src.ReceiverFullName))
                .ForMember(dest => dest.ReceiverUserName, opt => opt.MapFrom(src => src.ReceiverUserName))
                .ForMember(dest => dest.ReceiverProfilePictureUrl, opt => opt.MapFrom(src => src.ReceiverProfilePictureUrl))
                .ForMember(dest => dest.IsPending, opt => opt.MapFrom(src => src.Status == Domain.Enums.FriendShipRequestStatus.Pending))
                .ForMember(dest => dest.StatusBadgeClass, opt => opt.MapFrom(src =>
                    src.Status == Domain.Enums.FriendShipRequestStatus.Accepted
                        ? "bg-success"
                        : src.Status == Domain.Enums.FriendShipRequestStatus.Pending
                            ? "bg-warning"
                            : "bg-danger"))
                .ForMember(dest => dest.DisplaySentDate, opt => opt.MapFrom(src => src.CreatedAt.ToString()))
                .ForMember(dest => dest.StatusText, opt => opt.MapFrom(src =>
                    src.Status == Domain.Enums.FriendShipRequestStatus.Pending
                        ? "En espera"
                        : src.Status == Domain.Enums.FriendShipRequestStatus.Cancelled
                            ? "Cancelada"
                            : src.Status == Domain.Enums.FriendShipRequestStatus.Accepted
                                ? "Aceptada"
                                : src.Status == Domain.Enums.FriendShipRequestStatus.Rejected
                                    ? "Rechazada"
                                    : ""));


            // 3. Mapeo de EligibleUserReadDto a EligibleUserVM
            CreateMap<EligibleUserReadDto, EligibleUserVM>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.id.ToString()))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePictureUrl))
                .ForMember(dest => dest.CommonFriendsCount, opt => opt.MapFrom(src => src.CommonFriendsCount));
        }
    }
}
