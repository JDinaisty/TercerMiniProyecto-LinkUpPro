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
    /// Interfaz del servicio para la gestión de Comentarios y Respuestas (Hilos).
    /// Implementa lectura, escritura y cambio de estado lógico.
    /// </summary>
    public interface ICommentService : IGenericReadService<CommentReadDto>, IGenericWriteService<CommentWriteDto>, IStatusService
    {
        /// <summary>
        /// Obtiene todos los comentarios de una publicación específica.
        /// </summary>
        Task<IEnumerable<CommentViewModel>> GetCommentsByPostIdAsync(Guid postId);


    }
}
