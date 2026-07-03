using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO para mostrar a un amigo en el listado o consultar su perfil.
    /// </summary>
    public record FriendProfileReadDto(
        Guid id, // Id del ApplicationUser (Amigo)
        string FirstName,
        string LastName,
        string UserName,
        string? ProfilePicturePath,
        int CommonFriendsCount
    ) : ReadDto(id);
}
