using Application.Dtos;
using Domain.Enums;

namespace Application.DTOs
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
