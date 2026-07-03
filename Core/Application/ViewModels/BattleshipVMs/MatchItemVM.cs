using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.BattleshipVMs
{
    public class MatchItemVM
    {
        public Guid Id { get; set; }
        public string OpponentName { get; set; }
        public DateTime StartedAt { get; set; }
        public double DurationHours { get; set; }
        public string Result { get; set; } // "Ganada" / "Perdida"
        public string Winner { get; set; } // "Yo" / Nombre
    }
}
