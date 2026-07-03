using Application.Interfaces.Generics;
using Domain.Entities;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IFriendRequestReadRepository : IGenericReadRepository<FriendRequest>
    {
        /// <summary>
        /// Obtiene las solicitudes recibidas que están pendientes de respuesta.
        /// </summary>
        Task<IReadOnlyList<FriendRequest>> GetPendingRequestsForUserAsync(string receiverId);

        /// <summary>
        /// Verifica si existe una solicitud pendiente entre dos usuarios en cualquier dirección.
        /// </summary>
        Task<bool> HasPendingRequestBetweenUsersAsync(string userId1, string userId2);

        /// <summary>
        /// Obtiene el conteo de solicitudes pendientes (para el Badge del Sidebar).
        /// </summary>
        Task<int> GetPendingCountAsync(string receiverId);
        Task<IReadOnlyList<FriendRequest>> GetSentRequestsForUserAsync(string userId);
    }
}
