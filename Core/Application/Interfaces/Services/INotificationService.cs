using Application.Interfaces.Generics;
using Application.ViewModels;
using Domain.Enums;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    /// <summary>
    /// Interfaz del servicio para Notificaciones.
    /// </summary>
    public interface INotificationService : IGenericReadService<NotificationReadDto>
    {
        /// <summary>
        /// Obtiene el conteo de notificaciones no leídas para el badge del menú.
        /// </summary>
        Task<int> GetUnreadCountAsync(string userId);

        /// <summary>
        /// Marca una notificación específica como leída.
        /// </summary>
        Task MarkAsReadAsync(Guid notificationId, string userId);

        /// <summary>
        /// Marca todas las notificaciones de un usuario como leídas.
        /// </summary>
        Task MarkAllAsReadAsync(string userId);


        /// <summary>
        /// Obtiene todas las notificaciones de un usuario específico
        /// </summary>
        Task<IEnumerable<NotificationVM>> GetAllForUserAsync(string userId);

        /// <summary>
        /// Genera una notificacion
        /// </summary>
        Task CreateNotificationAsync(string receiverId, string triggerUserId, NotificationType type, Guid contentId);

        Task<NotificationReadDto?> GetByIdAndUserAsync(Guid id, string userId);
        Task<bool> ValidatePostAccessAsync(Guid postId, string userId);
    }
}
