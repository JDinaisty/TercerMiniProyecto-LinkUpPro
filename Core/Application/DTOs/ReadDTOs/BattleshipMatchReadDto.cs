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
    /// DTO para mostrar el resumen de una partida en el listado de Activas o Historial.
    /// </summary>
    public record BattleshipMatchReadDto(
        Guid id,
        Guid Player1Id,
        string Player1Username,
        Guid Player2Id,
        string Player2Username,
        MatchStatus Status,
        Guid CurrentTurnPlayerId,
        Guid? WinnerId,
        string? WinnerUsername,
        DateTime StartedAt,
        DateTime? FinishedAt,
        double DurationInHours
    ) : ReadDto(id);
}
