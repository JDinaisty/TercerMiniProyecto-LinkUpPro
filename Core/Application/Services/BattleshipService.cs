using Application.DTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Repositories.BattleshipMatch.Read;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Identity.Interfaces;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class BattleshipService : IBattleshipService
    {
        private readonly IBattleshipMatchReadRepository _matchReadRepo;
        private readonly IBattleshipMatchWriteRepository _matchWriteRepo;
        private readonly IShipReadRepository _shipReadRepo;
        private readonly IShipWriteRepository _shipWriteRepo;
        private readonly IAttackReadRepository _attackReadRepo;
        private readonly IAttackWriteRepository _attackWriteRepo;
        private readonly IFriendReadRepository _friendReadRepo;
        private readonly IAccountServiceForWebApp _accountService;

        public BattleshipService(
            IBattleshipMatchReadRepository matchReadRepo, IBattleshipMatchWriteRepository matchWriteRepo,
            IShipReadRepository shipReadRepo, IShipWriteRepository shipWriteRepo,
            IAttackReadRepository attackReadRepo, IAttackWriteRepository attackWriteRepo,
            IFriendReadRepository friendReadRepo,
            IAccountServiceForWebApp accountService)
        {
            _matchReadRepo = matchReadRepo;
            _matchWriteRepo = matchWriteRepo;
            _shipReadRepo = shipReadRepo;
            _shipWriteRepo = shipWriteRepo;
            _attackReadRepo = attackReadRepo;
            _attackWriteRepo = attackWriteRepo;
            _friendReadRepo = friendReadRepo;
            _accountService = accountService;
        }

        public async Task<IReadOnlyList<MatchItemDto>> GetActiveMatchesAsync(string userId)
        {
            var activeMatches = await _matchReadRepo.GetActiveMatchesForUserAsync(userId);
            var result = new List<MatchItemDto>();

            foreach (var m in activeMatches)
            {
                var oppId = m.Player1Id.ToString() == userId ? m.Player2Id : m.Player1Id;
                var opp = await _accountService.GetByIdAsync(oppId);

                result.Add(new MatchItemDto
                {
                    Id = m.Id,
                    OpponentName = opp?.UserName ?? "Usuario Desconocido",
                    StartedAt = m.CreatedAt,
                    DurationHours = (DateTime.UtcNow - m.CreatedAt).TotalHours
                });
            }
            return result;
        }

        public async Task<IReadOnlyList<MatchItemDto>> GetHistoryMatchesAsync(string userId)
        {
            var historyMatches = await _matchReadRepo.GetFinishedMatchesForUserAsync(userId);
            var result = new List<MatchItemDto>();

            foreach (var m in historyMatches)
            {
                var oppId = m.Player1Id.ToString() == userId ? m.Player2Id : m.Player1Id;
                var opp = await _accountService.GetByIdAsync(oppId);
                bool iWon = m.WinnerId.ToString() == userId;

                result.Add(new MatchItemDto
                {
                    Id = m.Id,
                    OpponentName = opp?.UserName ?? "Usuario Desconocido",
                    StartedAt = m.CreatedAt,
                    FinishedAt = m.FinishedAt,
                    DurationHours = m.FinishedAt.HasValue ? (m.FinishedAt.Value - m.CreatedAt).TotalHours : 0,
                    Result = iWon ? "Ganada" : "Perdida",
                    WinnerName = iWon ? "Yo" : (opp?.UserName ?? "Oponente")
                });
            }
            return result;
        }

        public async Task<IReadOnlyList<AvailableFriendDto>> GetAvailableFriendsForMatchAsync(string userId, string searchTerm)
        {
            var friendIds = await _friendReadRepo.GetActiveFriendIdsAsync(userId);
            var result = new List<AvailableFriendDto>();

            foreach (var fId in friendIds)
            {
                if (await _matchReadRepo.HasActiveMatchBetweenUsersAsync(userId, fId)) continue;

                var friend = await _accountService.GetByIdAsync(Guid.Parse(fId));
                if (friend != null && friend.IsActiveAccount)
                {
                    if (string.IsNullOrEmpty(searchTerm) || friend.UserName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    {
                        result.Add(new AvailableFriendDto
                        {
                            Id = friend.Id.ToString(),
                            Username = friend.UserName,
                            ProfilePicture = friend.ProfilePicturePath
                        });
                    }
                }
            }
            return result;
        }

        public async Task<Guid> CreateMatchAsync(string creatorId, string opponentId)
        {
            // Validar que realmente sea un amigo activo antes de crear (Regla de negocio robusta)
            var friends = await _friendReadRepo.GetActiveFriendIdsAsync(creatorId);

            // Compara ignorando mayúsculas/minúsculas
            if (!friends.Any(f => f.Equals(opponentId, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("El usuario seleccionado no es un amigo válido o la amistad ha sido eliminada.");


            bool hasActive = await _matchReadRepo.HasActiveMatchBetweenUsersAsync(creatorId, opponentId);
            if (hasActive) throw new Exception("Ya existe una partida activa con este jugador.");

            var match = new Match
            {
                Id = Guid.NewGuid(),
                Player1Id = Guid.Parse(creatorId),
                Player2Id = Guid.Parse(opponentId),
                Status = MatchStatus.PlacingShips,
                CurrentTurnPlayerId = Guid.Parse(creatorId), // El creador tiene el primer turno al empezar a atacar
                CreatedAt = DateTime.UtcNow
            };

            await _matchWriteRepo.CreateAsync(match);
            return match.Id;
        }

        public async Task SurrenderAsync(Guid matchId, string playerId)
        {
            var match = await _matchReadRepo.GetByIdAsync(matchId);
            if (match == null || match.Status == MatchStatus.Finished) return;

            var pId = Guid.Parse(playerId);
            var winnerId = match.Player1Id == pId ? match.Player2Id : match.Player1Id;

            await _matchWriteRepo.UpdateAsync(matchId, m =>
            {
                m.Status = MatchStatus.Finished;
                m.WinnerId = winnerId;
                m.FinishedAt = DateTime.UtcNow;
            });
        }

        public async Task CheckAbandonmentTimeoutAsync(Guid matchId)
        {
            var match = await _matchReadRepo.GetByIdAsync(matchId);
            if (match != null && match.Status == MatchStatus.InProgress && match.TurnStartedAt.HasValue)
            {
                if ((DateTime.UtcNow - match.TurnStartedAt.Value).TotalHours >= 48)
                {
                    // Se rinde automáticamente el jugador que no jugó
                    await SurrenderAsync(matchId, match.CurrentTurnPlayerId.ToString());
                }
            }
        }

        public async Task<bool> PlaceShipAsync(Guid matchId, string playerId, int shipSize, int startX, int startY, ShipDirection direction)
        {
            var match = await _matchReadRepo.GetByIdAsync(matchId);
            if (match == null || match.Status != MatchStatus.PlacingShips) return false;

            var pId = Guid.Parse(playerId);
            var existingShips = await _shipReadRepo.GetPlayerShipsInMatchAsync(matchId, playerId);
            if (existingShips.Count >= 5) return false; // Ya posicionó todos

            var proposedCoords = GetCoordinates(startX, startY, shipSize, direction);

            // Validar límites 12x12
            if (proposedCoords.Any(c => c.x < 0 || c.x >= 12 || c.y < 0 || c.y >= 12)) return false;

            // Validar superposición
            var occupiedCoords = existingShips.SelectMany(s => GetCoordinates(s.StartX, s.StartY, (int)s.Size, s.Direction)).ToList();
            if (proposedCoords.Any(pc => occupiedCoords.Contains(pc))) return false;

            await _shipWriteRepo.CreateAsync(new Ship
            {
                Id = Guid.NewGuid(),
                MatchId = matchId,
                PlayerId = pId,
                Size = (ShipSize)shipSize,
                StartX = startX,
                StartY = startY,
                Direction = direction,
                IsPlaced = true,
                CreatedAt = DateTime.UtcNow
            });

            // Verificar si ambos jugadores ya colocaron sus 5 barcos
            var p1Ships = await _shipReadRepo.GetPlayerShipsInMatchAsync(matchId, match.Player1Id.ToString());
            var p2Ships = await _shipReadRepo.GetPlayerShipsInMatchAsync(matchId, match.Player2Id.ToString());

            if (p1Ships.Count == 5 && p2Ships.Count == 5)
            {
                await _matchWriteRepo.UpdateAsync(matchId, m =>
                {
                    m.Status = MatchStatus.InProgress;
                    m.TurnStartedAt = DateTime.UtcNow;
                });
            }

            return true;
        }

        public async Task<AttackResultDto> ExecuteAttackAsync(Guid matchId, string attackerId, int targetX, int targetY)
        {
            var match = await _matchReadRepo.GetByIdAsync(matchId);
            var aId = Guid.Parse(attackerId);
            if (match == null || match.Status != MatchStatus.InProgress || match.CurrentTurnPlayerId != aId)
                throw new Exception("No es tu turno o la partida no es válida.");

            if (await _attackReadRepo.HasAttackedCoordinateAsync(matchId, attackerId, targetX, targetY))
                throw new Exception("Ya atacaste esta coordenada.");

            var opponentId = match.Player1Id == aId ? match.Player2Id : match.Player1Id;
            var opponentShips = await _shipReadRepo.GetPlayerShipsInMatchAsync(matchId, opponentId.ToString());

            bool isHit = false;
            bool isSunk = false;
            Guid? sunkShipId = null;

            foreach (var ship in opponentShips)
            {
                var coords = GetCoordinates(ship.StartX, ship.StartY, (int)ship.Size, ship.Direction);
                if (coords.Contains((targetX, targetY)))
                {
                    isHit = true;
                    // Comprobar si se hundió (Si todos los demás puntos del barco ya fueron atacados)
                    var previousAttacks = await _attackReadRepo.GetAllAsync(a => a.MatchId == matchId && a.AttakerId == aId && a.IsHit);
                    var hitCoords = previousAttacks.Select(a => (a.X, a.Y)).ToList();
                    hitCoords.Add((targetX, targetY)); // Agregar el actual

                    if (coords.All(c => hitCoords.Contains(c)))
                    {
                        isSunk = true;
                        sunkShipId = ship.Id;
                        await _shipWriteRepo.UpdateAsync(ship.Id, s => s.IsSunk = true);
                    }
                    break;
                }
            }

            var attack = new Attack { Id = Guid.NewGuid(), MatchId = matchId, AttakerId = aId, X = targetX, Y = targetY, IsHit = isHit, CreatedAt = DateTime.UtcNow };
            await _attackWriteRepo.CreateAsync(attack);

            // Verificar si ganó (hundió los 5)
            bool matchFinished = false;
            Guid? winnerId = null;
            if (isSunk)
            {
                var oppShipsUpdated = await _shipReadRepo.GetPlayerShipsInMatchAsync(matchId, opponentId.ToString());
                if (oppShipsUpdated.All(s => s.IsSunk))
                {
                    matchFinished = true;
                    winnerId = aId;
                    await _matchWriteRepo.UpdateAsync(matchId, m => { m.Status = MatchStatus.Finished; m.WinnerId = aId; m.FinishedAt = DateTime.UtcNow; });
                }
            }

            if (!matchFinished)
            {
                await _matchWriteRepo.UpdateAsync(matchId, m => { m.CurrentTurnPlayerId = opponentId; m.TurnStartedAt = DateTime.UtcNow; });
            }

            return new AttackResultDto(attack.Id, isHit, isSunk, matchFinished, winnerId);
        }

        public async Task<IReadOnlyList<ShipReadDto>> GetPlacedShipsAsync(Guid matchId, string playerId)
        {
            var ships = await _shipReadRepo.GetPlayerShipsInMatchAsync(matchId, playerId);
            return ships.Select(s => new ShipReadDto(s.Id, (int)s.Size, s.StartX, s.StartY, s.Direction, s.IsSunk)).ToList();
        }

        public async Task<IReadOnlyList<AttackReadDto>> GetAttackBoardAsync(Guid matchId, string playerId)
        {
            var pId = Guid.Parse(playerId);
            var attacks = await _attackReadRepo.GetAllAsync(a => a.MatchId == matchId && a.AttakerId == pId);
            return attacks.Select(a => new AttackReadDto(a.Id, a.AttakerId, a.X, a.Y, a.IsHit)).ToList();
        }

        public async Task<BattleshipMatchReadDto> GetByIdAsync(Guid id)
        {
            var m = await _matchReadRepo.GetByIdAsync(id);
            if (m == null) return null;

            return new BattleshipMatchReadDto(
                m.Id, m.Player1Id, "",
                m.Player2Id, "",
                m.Status, m.CurrentTurnPlayerId, m.WinnerId,
                "", m.CreatedAt, m.FinishedAt, 0);
        }

        // Helper matemático privado
        private List<(int x, int y)> GetCoordinates(int startX, int startY, int size, ShipDirection dir)
        {
            var coords = new List<(int, int)>();
            for (int i = 0; i < size; i++)
            {
                if (dir == ShipDirection.Up) coords.Add((startX, startY - i));
                else if (dir == ShipDirection.Down) coords.Add((startX, startY + i));
                else if (dir == ShipDirection.Left) coords.Add((startX - i, startY));
                else if (dir == ShipDirection.Right) coords.Add((startX + i, startY));
            }
            return coords;
        }
    }
}