using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    public interface IFriendWriteRepository : IGenericWriteRepository<Friendship>
    {
        /// <summary>
        /// Verifica si existe una amistad activa entre dos usuarios sin importar el orden.
        /// </summary>
        Task<bool> HasActiveFriendshipAsync(string userId1, string userId2);

        /// <summary>
        /// Obtiene la lista de IDs de todos los amigos activos de un usuario.
        /// </summary>
        Task<List<string>> GetActiveFriendIdsAsync(string userId);

        /// <summary>
        /// Obtiene la relación de amistad (activa o eliminada) entre dos usuarios.
        /// </summary>
        Task<Friendship?> GetFriendshipBetweenUsersAsync(string userId1, string userId2);
    }
}
