using Shared.DTOs;
using Application.Interfaces.Generics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    /// <summary>
    /// Interfaz del servicio para la gestión de Amistades.
    /// No implementa IGenericWriteService porque una amistad no se crea mediante un formulario CRUD,
    /// se crea internamente al aceptar una solicitud.
    /// </summary>
    public interface IFriendshipService : IGenericReadService<FriendReadDto>
    {
        /// <summary>
        /// Obtiene la lista de amigos activos de un usuario.
        /// </summary>
        Task<IReadOnlyList<FriendProfileReadDto>> GetActiveFriendsAsync(string userId);

        /// <summary>
        /// Calcula y obtiene la lista de amigos en común entre dos usuarios.
        /// </summary>
        Task<IReadOnlyList<FriendProfileReadDto>> GetCommonFriendsAsync(string userId1, string userId2);

        /// <summary>
        /// Elimina lógicamente una relación de amistad entre dos usuarios.
        /// </summary>
        Task RemoveFriendAsync(string userId, string friendId);
    }
}
