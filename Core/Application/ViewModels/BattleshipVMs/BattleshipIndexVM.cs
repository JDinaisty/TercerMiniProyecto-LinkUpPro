using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.BattleshipVMs
{
    public class BattleshipIndexVM
    {
        public List<MatchItemVM> ActiveMatches { get; set; } = new();
        public List<MatchItemVM> HistoryMatches { get; set; } = new();
        public int TotalPlayed { get; set; }
        public int TotalWon { get; set; }
        public int TotalLost { get; set; }
    }
}
