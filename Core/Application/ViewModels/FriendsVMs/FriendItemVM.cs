using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    /// <summary>
    /// ViewModel que representa a un solo amigo en el listado.
    /// </summary>
    public class FriendItemVM
    {
        public string FriendId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public int CommonFriendsCount { get; set; }
    }
}
