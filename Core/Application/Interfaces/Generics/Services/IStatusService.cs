using System;
using System.Threading.Tasks;

namespace Application.Interfaces.Generics
{
    /// <summary>
    /// Interfaz genérica para manejar el cambio de estado (activación/desactivación) lógica de las entidades.
    /// Solo debe ser implementada por los servicios de entidades que manejen un estado Activo/Inactivo.
    /// </summary>
    public interface IStatusService
    {
        /// <summary>Método genérico para activar una entidad</summary>
        /// <param name="id">Id de la entidad que se quiere activar</param>
        Task Activate(Guid id);

        /// <summary>Método genérico para desactivar una entidad</summary>
        /// <param name="id">Id de la entidad que se quiere desactivar</param>
        Task Desactivate(Guid id);
    }
}