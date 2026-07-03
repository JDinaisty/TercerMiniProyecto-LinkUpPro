using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO para el buscador de nuevos amigos (Listado de personas a las que les podemos enviar solicitud).
    /// </summary>
    public record EligibleUserReadDto(
        Guid id, // Id del usuario (ApplicationUser.Id)
        string FullName,
        string UserName,
        string? ProfilePictureUrl,
        int CommonFriendsCount
    ) : ReadDto(id);
}
