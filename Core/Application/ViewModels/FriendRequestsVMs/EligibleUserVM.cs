using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    /// <summary>
    /// ViewModel para los usuarios que aparecen en la búsqueda al crear una nueva solicitud.
    /// </summary>
    public class EligibleUserVM
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
        public int CommonFriendsCount { get; set; }
    }
}
