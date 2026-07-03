using Domain.Enums;
using System;

namespace Application.ViewModels
{
    public class NotificationVM
    {
        public Guid Id { get; set; }
        public string ActorName { get; set; } = string.Empty;
        public string? ActorProfilePicture { get; set; }
        public NotificationType Type { get; set; }
        public string Message { get; set; } = string.Empty;
        public Guid? ReferenceId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }

        // Propiedades de Presentación (UI)
        public string TimeAgo { get; set; } = string.Empty;       // Ej: "Hace 5 min"
        public string IconClass { get; set; } = string.Empty;     // Ej: "bi-heart-fill"
        public string BadgeColorClass { get; set; } = string.Empty; // Ej: "bg-danger"
    }
}
