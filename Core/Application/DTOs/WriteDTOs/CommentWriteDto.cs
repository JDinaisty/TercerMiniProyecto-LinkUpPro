using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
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
