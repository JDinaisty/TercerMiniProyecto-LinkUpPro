using Domain.Enums;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO para mostrar a un amigo en el listado de amistades.
    /// Combina datos de la entidad Friendship y del ApplicationUser (Identity).
    /// </summary>
    public record FriendReadDto(
        Guid id, // Id de la relación de amistad (Friendship.Id)
        Guid FriendUserId, // Id del usuario que es nuestro amigo
        string FullName,
        string UserName,
        string? ProfilePictureUrl,
        int CommonFriendsCount
    ) : ReadDto(id);

}
