using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface INotificationWriteRepository : IGenericWriteRepository<Notification>
    {
        /// <summary>
        /// Marca todas las notificaciones no leídas de un usuario como leídas en una sola transacción.
        /// </summary>
        Task MarkAllAsReadAsync(string userId);
    }
}
