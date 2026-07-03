using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Attack : BaseEntity
    {
        public Guid MatchId { get; set; }
        public Guid AttakerId { get; set; }

        public int X { get; set; }
        public int Y { get; set; }
        public bool IsHit { get; set; }
        public int TurnNumber { get; set; }
    }
}
