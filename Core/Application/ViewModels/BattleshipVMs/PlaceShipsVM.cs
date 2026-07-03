using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.BattleshipVMs
{
    public class PlaceShipsVM
    {
        public Guid MatchId { get; set; }
        public List<int> RemainingShips { get; set; } = new();
        public List<ShipItemVM> PlacedShips { get; set; } = new();
    }
}
