using System;
using System.Collections.Generic;

namespace Application.ViewModels.BattleshipVMs
{
    public class MatchResultVM
    {
        public Guid MatchId { get; set; }
        public string Mode { get; set; } // "MyAttacks", "OpponentAttacks", "MyShips"
        public string OpponentName { get; set; }
        public string Result { get; set; }
        
        public List<AttackItemVM> Attacks { get; set; } = new List<AttackItemVM>();
        public List<ShipItemVM> Ships { get; set; } = new List<ShipItemVM>();
    }
}