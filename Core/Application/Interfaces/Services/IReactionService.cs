using Shared.DTOs;
using Application.Interfaces.Generics;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    /// <summary>
    /// Interfaz del servicio para la gestión de Reacciones.
    /// No implementa los genéricos de escritura típicos porque la lógica es un "Toggle" (Alternar).
    /// </summary>
    public interface IReactionService : IGenericReadService<ReactionReadDto>
    {
        /// <summary>
        /// Registra, cambia o elimina una reacción de un usuario a una publicación.
        /// Si la reacción ya existe y es del mismo tipo, la elimina. Si es diferente, la actualiza.
        /// </summary>
        /// <param name="postId">Id de la publicación.</param>
        /// <param name="userId">Id del usuario que reacciona.</param>
        /// <param name="reactionType">Tipo de reacción (Like/Dislike).</param>
        Task<bool> ToggleReactionAsync(Guid postId, string userId, ReactionType reactionType);

        /// <summary>
        /// Elimina físicamente la reacción de un usuario a una publicación.
        /// </summary>
        Task RemoveReactionAsync(Guid postId, string userId);
    }
}
