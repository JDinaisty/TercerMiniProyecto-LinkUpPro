using Shared.Dtos;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO para mostrar una publicación en el feed.
    /// Contiene datos aplanados del autor y contadores pre-calculados de interacciones.
    /// </summary>
    public record PostReadDto(
        Guid id,
        Guid UserId,
        string AuthorName,
        string AuthorUsername,
        string? AuthorProfilePicture,
        string Content,
        ContentType Type,
        string? YoutubeVideoUrl,
        string? ImagePath,
        PrivacyLevel Privacy,
        bool AllowComments,
        bool IsEdited,
        DateTime CreatedAt,
        int LikeCount,
        int DislikeCount,
        int CommentCount
    ) : ReadDto(id);
}
