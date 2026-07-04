using Domain.Enums;

namespace Domain.Entities
{
    public class Notification : BaseEntity
    {
        public string ReceiverId { get; set; } = string.Empty;

        public string TriggerUserId { get; set; } = string.Empty;

        public NotificationType Type { get; set; }
        public Guid ContentId { get; set; } // ID del Post o Comentario relacionado
        public bool IsRead { get; set; } = false;
        public DateTime ReadAt { get; set; }
    }
}
