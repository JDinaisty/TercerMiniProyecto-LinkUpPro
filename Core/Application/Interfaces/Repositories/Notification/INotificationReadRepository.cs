using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface INotificationReadRepository : IGenericReadRepository<Notification>
    {
        /// <summary>
        /// Obtiene las notificaciones no leídas de un usuario.
        /// </summary>
        Task<IReadOnlyList<Notification>> GetUnreadNotificationsAsync(string userId);

        /// <summary>
        /// Obtiene el conteo de notificaciones no leídas (para el Badge del Sidebar).
        /// </summary>
        Task<int> GetUnreadCountAsync(string userId);
    }
}
