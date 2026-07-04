using Application.Dtos;

namespace Application.DTOs
{
    /// <summary>
    /// DTO para la creación y edición de comentarios o respuestas anidadas.
    /// </summary>
    public class CommentWriteDto : WriteDto
    {
        public Guid PostId { get; set; }
        public Guid UserId { get; set; }
        /// <summary>
        /// Si tiene valor, indica que este comentario es una respuesta a otro comentario (Hilo).
        /// </summary>
        public Guid? ParentCommentId { get; set; }

        public string Content { get; set; } = string.Empty;
    }
}
