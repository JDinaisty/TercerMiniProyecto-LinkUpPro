using Application.Interfaces.Generics;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories
{
    // ==========================================
    // MÓDULO: RED SOCIAL (POSTS, COMENTARIOS, REACCIONES)
    // ==========================================

    public interface IPostReadRepository : IGenericReadRepository<Post>
    {
        /// <summary>
        /// Obtiene el feed de publicaciones del usuario (sus posts + posts de sus amigos activos).
        /// </summary>
        Task<IReadOnlyList<Post>> GetFeedForUserAsync(string userId, List<string> activeFriendIds);

        /// <summary>
        /// Obtiene todas las publicaciones creadas exclusivamente por un usuario.
        /// </summary>
        Task<IReadOnlyList<Post>> GetByUserIdAsync(string userId);
    }
}