using Shared.Dtos;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs 
{
    /// <summary>
    /// DTO para mostrar una solicitud de amistad (Sirve tanto para Recibidas como Enviadas).
    /// Contiene la información de ambas partes para que el controlador decida qué mostrar.
    /// </summary>
    public record FriendRequestReadDto(
        Guid id, // Id de la solicitud (FriendRequest.Id)
        Guid SenderId,
        string SenderFullName,
        string SenderUserName,
        string? SenderProfilePictureUrl,
        Guid ReceiverId,
        string ReceiverFullName,
        string ReceiverUserName,
        string? ReceiverProfilePictureUrl,
        FriendShipRequestStatus Status,
        DateTime CreatedAt,
        DateTime? RespondedAt,
        int CommonFriendsCount
    ) : ReadDto(id);
}
