using Application.DTOs;
using Domain.Enums;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces.Services
{
    public interface IBattleshipService
    {
        Task<Guid> CreateMatchAsync(string creatorId, string opponentId);
        Task SurrenderAsync(Guid matchId, string playerId);
        Task CheckAbandonmentTimeoutAsync(Guid matchId);
        Task<bool> PlaceShipAsync(Guid matchId, string playerId, int shipSize, int startX, int startY, ShipDirection direction);
        Task<AttackResultDto> ExecuteAttackAsync(Guid matchId, string attackerId, int targetX, int targetY);
        
        Task<IReadOnlyList<ShipReadDto>> GetPlacedShipsAsync(Guid matchId, string playerId);
        Task<IReadOnlyList<AttackReadDto>> GetAttackBoardAsync(Guid matchId, string playerId);
        Task<BattleshipMatchReadDto> GetByIdAsync(Guid matchId);

        // Nuevos métodos para extraer la lógica del Controlador hacia el Servicio
        Task<IReadOnlyList<MatchItemDto>> GetActiveMatchesAsync(string userId);
        Task<IReadOnlyList<MatchItemDto>> GetHistoryMatchesAsync(string userId);
        Task<IReadOnlyList<AvailableFriendDto>> GetAvailableFriendsForMatchAsync(string userId, string searchTerm);
    }
}