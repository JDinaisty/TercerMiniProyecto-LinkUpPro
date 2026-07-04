using Domain.Enums;

namespace Application.ViewModels.BattleshipVMs
{
    public class ShipItemVM
    {
        public int Size { get; set; }
        public int StartX { get; set; }
        public int StartY { get; set; }
        public ShipDirection Direction { get; set; }
    }
}
