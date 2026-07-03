using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Entities
{
    public class Ship : BaseEntity
    {
        public Guid MatchId { get; set; }
        public Guid PlayerId { get; set; }
        public ShipSize Size { get; set; }
        public int StartX { get; set; }
        public int StartY { get; set; }
        public ShipDirection Direction { get; set; }
        public bool IsPlaced { get; set; } = false;
        public bool IsSunk { get; set; } = false;
    }
}
