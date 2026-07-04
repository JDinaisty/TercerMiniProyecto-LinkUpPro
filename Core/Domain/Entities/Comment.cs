namespace Domain.Entities
{
    public class Comment : BaseEntity
    {
        public string Content { get; set; } = string.Empty;
        public bool IsEdited { get; set; } = false;

        public Guid PostId { get; set; }

        public required Guid UserId { get; set; }

        // Soporte para respuestas anidadas (Hilos)
        public Guid? ParentCommentId { get; set; }
        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    }
}
