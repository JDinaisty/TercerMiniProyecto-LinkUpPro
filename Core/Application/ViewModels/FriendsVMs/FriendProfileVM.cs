using System.Collections.Generic;

namespace Application.ViewModels
{
    public class FriendProfileVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string? ProfilePicturePath { get; set; }
        public int CommonFriendsCount { get; set; }

        // Lista de publicaciones visibles del amigo
        public List<PostViewModel> Posts { get; set; } = new List<PostViewModel>();
    }
}