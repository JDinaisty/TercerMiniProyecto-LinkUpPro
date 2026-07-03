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
    /// DTO simple para consultar la reacción de un usuario.
    /// </summary>
    public record ReactionReadDto(
        Guid id,
        Guid PostId,
        Guid UserId,
        ReactionType Type
    ) : ReadDto(id);
}
