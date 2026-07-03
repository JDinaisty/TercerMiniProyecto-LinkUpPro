using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO para eliminar una amistad existente.
    /// </summary>
    public class DeleteFriendshipDto : WriteDto
    {
        public Guid UserId { get; set; } // Quien solicita eliminar
        public Guid FriendUserId { get; set; } // El amigo a eliminar
    }
}
