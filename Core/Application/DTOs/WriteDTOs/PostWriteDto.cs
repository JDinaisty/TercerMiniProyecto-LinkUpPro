using Application.Dtos;
using Domain.Enums;

namespace Application.DTOs
{
    /// <summary>
    /// DTO para la creación y actualización de publicaciones (Posts).
    /// Contiene solo los datos mutables por el usuario.
    /// </summary>
    public class PostWriteDto : WriteDto
    {
        public required Guid UserId { get; set; }
        public string Content { get; set; } = string.Empty;

        // Solo uno de estos dos contendrá valor dependiendo del tipo seleccionado
        public ContentType Type { get; set; }
        public string? ImagePath { get; set; }
        public string? YoutubeVideoUrl { get; set; }

        public PrivacyLevel Privacy { get; set; }
        public bool AllowComments { get; set; }
    }
}
