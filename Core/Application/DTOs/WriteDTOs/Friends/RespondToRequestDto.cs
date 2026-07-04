using Application.Dtos;

namespace Application.DTOs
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
