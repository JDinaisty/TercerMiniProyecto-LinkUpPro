using Application.Dtos;
using Domain.Enums;

namespace Application.DTOs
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
