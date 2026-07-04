using Domain.Enums;

namespace Domain.Entities
{
    public class FriendRequest : BaseEntity
    {
        public Guid SenderId { get; set; }
        public Guid ReceverId { get; set; }
        public FriendShipRequestStatus Status { get; set; }
        public bool IsVisibleForSender { get; set; } = true;
        public DateTime? RespondedAt { get; set; }
        public DateTime? CancelldAt { get; set; }

    }
}
