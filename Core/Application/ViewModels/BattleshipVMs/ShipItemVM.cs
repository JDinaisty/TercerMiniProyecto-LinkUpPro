using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
