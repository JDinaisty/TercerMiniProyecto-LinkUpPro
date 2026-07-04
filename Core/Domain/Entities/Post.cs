using Domain.Enums;

namespace Domain.Entities
{
    public class Post : BaseEntity
    {
        public string Content { get; set; } = string.Empty;
        public ContentType Type { get; set; }
        public string? ContentUrl { get; set; }
        public PrivacyLevel Privacy { get; set; } = PrivacyLevel.FriendsOnly;
        public bool AllowComments { get; set; } = true;
        public bool IsEdited { get; set; } = false;

        public required Guid UserId { get; set; }

        //Propiedades de navegacion
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Reaction> Reactions { get; set; } = new List<Reaction>();
    }
}
