using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    /// <summary>
    /// ViewModel para una solicitud que nos han enviado a nosotros (Pendiente de responder).
    /// </summary>
    public class ReceivedRequestVM
    {
        public string RequestId { get; set; } = string.Empty;
        public string SenderFullName { get; set; } = string.Empty;
        public string SenderUserName { get; set; } = string.Empty;
        public string? SenderProfilePictureUrl { get; set; }
        public int CommonFriendsCount { get; set; }

        // Propiedad formateada para la UI, ej: "Enviada hace 2 días"
        public string DisplaySentDate { get; set; } = string.Empty;
    }
}
