using Application.Dtos;

namespace Application.DTOs
{
    /// <summary>
    /// DTO especial (no de base de datos directa) devuelto al ejecutar un ataque
    /// para informar al controlador del estado inmediato de la jugada.
    /// </summary>
    public record AttackResultDto(
        Guid id, // Id del ataque registrado
        bool IsHit,
        bool SunkShip, // Verdadero si este ataque hundió un barco completo
        bool MatchFinished, // Verdadero si este ataque acabó el juego
        Guid? WinnerId
    ) : ReadDto(id);
}
