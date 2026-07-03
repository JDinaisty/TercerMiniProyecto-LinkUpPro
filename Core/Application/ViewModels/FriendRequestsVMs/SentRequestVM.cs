using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    /// <summary>
    /// ViewModel para una solicitud que nosotros enviamos a otra persona.
    /// </summary>
    public class SentRequestVM
    {
        public string RequestId { get; set; } = string.Empty;
        public string ReceiverFullName { get; set; } = string.Empty;
        public string ReceiverUserName { get; set; } = string.Empty;
        public string? ReceiverProfilePictureUrl { get; set; }

        // Propiedades de estado preparadas para Bootstrap
        public string StatusBadgeClass { get; set; } = string.Empty; // ej: "bg-warning", "bg-success"
        public string StatusText { get; set; } = string.Empty; // ej: "En espera", "Aceptada"
        public string DisplaySentDate { get; set; } = string.Empty;

        // Bandera que facilita a la vista saber si debe mostrar el botón "Cancelar"
        public bool IsPending { get; set; }
    }
}
