using Application.Dtos;

namespace Application.DTOs
{
    /// <summary>
    /// DTO para reconstruir visualmente el tablero de ataque (aciertos y fallos).
    /// </summary>
    public record AttackReadDto(
        Guid id,
        Guid AttackerId,
        int TargetX,
        int TargetY,
        bool IsHit // true = Rojo (Acierto), false = Verde (Fallo/Agua)
    ) : ReadDto(id);
}
