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
    /// DTO para listar las notificaciones del usuario.
    /// </summary>
    public record NotificationReadDto(
        Guid id,
        string ActorName, // Quien generó la acción
        string? ActorProfilePicture,
        NotificationType Type,
        string Message, // Mensaje pre-formateado (ej: "Juan comentó tu publicación")
        Guid ReferenceId, // Id del post/comentario para el redireccionamiento
        bool IsRead,
        DateTime CreatedAt
    ) : ReadDto(id);
}
