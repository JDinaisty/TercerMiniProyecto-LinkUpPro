using Shared.Dtos;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs
{
    /// <summary>
    /// DTO para mostrar los barcos posicionados en un tablero (radar propio o historial).
    /// </summary>
    public record ShipReadDto(
        Guid id,
        int Size,
        int StartX,
        int StartY,
        ShipDirection Direction,
        bool IsSunk
    ) : ReadDto(id);
}
