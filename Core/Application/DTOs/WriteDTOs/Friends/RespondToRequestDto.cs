using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO para acciones sobre una solicitud existente (Aceptar, Rechazar, Cancelar, Ocultar).
    /// </summary>
    public class RespondToRequestDto : WriteDto
    {
        public Guid RequestId { get; set; }

        /// <summary>
        /// ID del usuario que está ejecutando la acción (para validar autorización en el servicio).
        /// </summary>
        public Guid UserId { get; set; }
    }
}
