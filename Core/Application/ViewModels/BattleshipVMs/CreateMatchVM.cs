namespace Application.ViewModels.BattleshipVMs
{
    public class CreateMatchVM
    {
        public List<FriendSelectionVM> AvailableFriends { get; set; } = new();
        public string SearchTerm { get; set; }
        public string SelectedFriendId { get; set; }
    }
}
