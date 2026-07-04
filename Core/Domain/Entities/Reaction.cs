using Domain.Enums;

namespace Domain.Entities
{
    public class Reaction : BaseEntity
    {
        public Guid PostId { get; set; }
        public required Guid UserId { get; set; }
        public ReactionType Type { get; set; }

    }
}
