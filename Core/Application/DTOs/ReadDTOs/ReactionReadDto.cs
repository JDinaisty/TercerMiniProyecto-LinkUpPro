using Application.Dtos;
using Domain.Enums;

namespace Application.DTOs
{
    /// <summary>
    /// DTO simple para consultar la reacción de un usuario.
    /// </summary>
    public record ReactionReadDto(
        Guid id,
        Guid PostId,
        Guid UserId,
        ReactionType Type
    ) : ReadDto(id);
}
