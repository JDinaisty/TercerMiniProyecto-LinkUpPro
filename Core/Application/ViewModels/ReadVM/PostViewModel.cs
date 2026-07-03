using Domain.Enums;
using System;
using System.Collections.Generic;

namespace Application.ViewModels
{
    public class PostViewModel
    {
        public Guid Id { get; set; }

        // Datos del autor
        public Guid AuthorId { get; set; }
        public string AuthorName { get; set; }
        public string AuthorUsername { get; set; }
        public string AuthorProfilePicture { get; set; }

        // Contenido
        public string Content { get; set; } // Cambiado de 'Body' a 'Content' para coincidir con tu entidad/DTO
        public string MediaUrl { get; set; }
        public bool IsVideoPost { get; set; }
        public PrivacyLevel Privacy { get; set; }
        public bool AllowComments { get; set; }

        // Metadatos
        public string DisplayDate { get; set; }
        public bool IsEdited { get; set; }

        // Estadísticas e Interacciones
        public int LikeCount { get; set; }
        public int DislikeCount { get; set; }
        public int CommentCount { get; set; }

        // Estado del usuario actual respecto al post
        public string CurrentUserId { get; set; } // Necesario para saber si mostrar Editar/Eliminar
        public bool IsLikedByUser { get; set; }
        public bool IsDislikedByUser { get; set; }

        public IEnumerable<CommentViewModel> RecentComments { get; set; }
    }
}