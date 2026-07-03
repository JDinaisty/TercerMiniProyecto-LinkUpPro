using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.BattleshipVMs
{
    public class AttackItemVM
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsHit { get; set; }
    }
}

