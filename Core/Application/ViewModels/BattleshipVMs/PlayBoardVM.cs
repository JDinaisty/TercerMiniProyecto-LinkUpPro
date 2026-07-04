namespace Application.ViewModels.BattleshipVMs
{
    public class PlayBoardVM
    {
        public Guid MatchId { get; set; }
        public bool IsMyTurn { get; set; }
        public bool OpponentIsReady { get; set; }
        public List<AttackItemVM> MyAttacks { get; set; } = new();
    }
}
