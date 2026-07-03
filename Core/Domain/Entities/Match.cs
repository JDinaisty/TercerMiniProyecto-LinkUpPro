using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Entities
{
    public class Match : BaseEntity
    {
        public Guid Player1Id { get; set; }
        public Guid Player2Id { get; set; }
        public MatchStatus Status { get; set; } = MatchStatus.PlacingShips;
        public Guid CurrentTurnPlayerId { get; set; }
        public Guid WinnerId { get; set; }
        public DateTime? TurnStartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }

    }
}
