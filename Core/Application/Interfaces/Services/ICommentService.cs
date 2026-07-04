using Application.DTOs;
using Application.Interfaces.Generics;
using Application.ViewModels;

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
