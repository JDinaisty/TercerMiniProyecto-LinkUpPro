using System;
using System.Collections.Generic;

namespace Application.ViewModels
{
    public class CommentViewModel
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string TimeAgo { get; set; }
        public bool IsEdited { get; set; }

        public Guid UserId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        
        // ¡AGREGADO! Necesario para mostrar el @Username en la vista
        public string AuthorUsername { get; set; } = string.Empty; 
        public string? AuthorProfilePicture { get; set; }

        // Si es una respuesta, esto ayuda a la UI a renderizar el hilo
        public Guid? ParentCommentId { get; set; }
        
        public IEnumerable<CommentViewModel> Replies { get; set; } = new List<CommentViewModel>();
    }
}