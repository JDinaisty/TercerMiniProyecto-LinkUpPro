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
    public interface ICommentReadRepository : IGenericReadRepository<Comment>
    {
        /// <summary>
        /// Obtiene todos los comentarios principales de una publicación.
        /// </summary>
        Task<IReadOnlyList<CommentReadDto>> GetMainCommentsByPostIdAsync(Guid postId);

        /// <summary>
        /// Obtiene todas las respuestas (hilos) de un comentario padre.
        /// </summary>
        Task<IReadOnlyList<CommentReadDto>> GetRepliesByParentIdAsync(Guid parentCommentId);
    }
}
