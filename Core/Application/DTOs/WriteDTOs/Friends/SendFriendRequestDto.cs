using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO para enviar una nueva solicitud de amistad.
    /// </summary>
    public class SendFriendRequestDto : WriteDto
    {
        public Guid SenderId { get; set; }
        public Guid ReceiverId { get; set; }
    }
}
