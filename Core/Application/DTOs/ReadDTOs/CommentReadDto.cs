using Shared.Dtos;
using System;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO para mostrar un comentario o respuesta.
    /// </summary>
    public record CommentReadDto(
        Guid id,
        Guid PostId,
        Guid? ParentCommentId,
        Guid AuthorId,
        string AuthorName,
        string AuthorUsername,
        string? AuthorProfilePicture,
        string Content,
        bool IsEdited,
        DateTime CreatedAt
    ) : ReadDto(id)
    {
        // El constructor vacío que AutoMapper necesita para funcionar
        public CommentReadDto() : this(
            Guid.Empty,
            Guid.Empty,
            null,
            Guid.Empty,
            string.Empty,
            string.Empty,
            null,
            string.Empty,
            false,
            DateTime.MinValue)
        {
        }
    }
}
