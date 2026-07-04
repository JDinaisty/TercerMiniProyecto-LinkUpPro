using Application.Dtos;

namespace Application.DTOs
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
