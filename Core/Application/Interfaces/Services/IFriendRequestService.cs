using Application.Interfaces.Generics;
using Application.ViewModels;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    /// <summary>
    /// Interfaz del servicio para la gestión de Solicitudes de Amistad.
    /// Operaciones dirigidas por acciones específicas de dominio en lugar de CRUD genérico.
    /// </summary>
    public interface IFriendRequestService : IGenericReadService<FriendRequestReadDto>
    {
        /// <summary>
        /// Envía una nueva solicitud de amistad, validando reglas de negocio.
        /// </summary>
        Task<ResponseDto> SendRequestAsync(SendFriendRequestDto dto);

        /// <summary>
        /// Acepta una solicitud de amistad pendiente y crea/reactiva la relación de amistad.
        /// </summary>
        Task AcceptRequestAsync(Guid requestId, Guid receiverId);

        /// <summary>
        /// Rechaza una solicitud de amistad pendiente.
        /// </summary>
        Task RejectRequestAsync(Guid requestId, string receiverId);

        /// <summary>
        /// Cancela una solicitud de amistad que aún no ha sido respondida.
        /// </summary>
        Task CancelRequestAsync(Guid requestId, string senderId);

        /// <summary>
        /// Oculta una solicitud del historial del emisor (Eliminación lógica de visibilidad).
        /// </summary>
        Task HideFromHistoryAsync(Guid requestId, string senderId);

        /// <summary>
        /// Obtiene los usuarios elegibles a los que se les puede enviar una solicitud.
        /// </summary>
        Task<IEnumerable<EligibleUserVM>> GetEligibleUsersForRequestAsync(Guid currentUserId, string? searchTerm = null);

        /// <summary>
        /// Obtiene la cuenta de solicitudes Pendientes.
        /// </summary>
        Task<int> GetPendingCountAsync(string userId);

        /// <summary>
        /// Obtiene los usuarios elegibles a los que se les puede enviar una solicitud.
        /// </summary>
        Task<List<ReceivedRequestVM>> GetPendingAsync(string userId);

        Task<List<SentRequestVM>> GetSentAsync(string userId);
    }
}
