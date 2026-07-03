using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO simple para devolver los totales del resumen de la pantalla Amigos.
    /// (No hereda de ReadDto porque no representa una entidad de base de datos directamente).
    /// </summary>
    public class FriendshipSummaryDto
    {
        public int TotalFriendsCount { get; set; }
        public int AvailablePostsCount { get; set; }
    }
}
