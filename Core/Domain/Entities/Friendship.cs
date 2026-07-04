using Domain.Enums;

namespace Domain.Entities
{
    public class Friendship : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid FriendId { get; set; }
        public FriendShipRequestStatus Status { get; set; }
    }
}
