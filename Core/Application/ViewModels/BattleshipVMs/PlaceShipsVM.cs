namespace Application.ViewModels.BattleshipVMs
{
    public class PlaceShipsVM
    {
        public Guid MatchId { get; set; }
        public List<int> RemainingShips { get; set; } = new();
        public List<ShipItemVM> PlacedShips { get; set; } = new();
    }
}
