using Application.Interfaces.Repositories;
using Application.Interfaces.Repositories.BattleshipMatch.Read;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class BattleshipMatchRepository : IBattleshipMatchReadRepository, IBattleshipMatchWriteRepository
    {
        private readonly ApplicationDBContext _dbContext;
        public BattleshipMatchRepository(ApplicationDBContext dbContext) => _dbContext = dbContext;

        public async Task CreateAsync(Match entity)
        {
            await _dbContext.Matches.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Guid id, Action<Match> UpdateAction)
        {
            var entity = await _dbContext.Matches.FindAsync(id);
            if (entity != null)
            {
                UpdateAction(entity);
                _dbContext.Update(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Match entity) { throw new NotImplementedException("No se eliminan partidas físicamente"); }

        public async Task<IReadOnlyList<Match>> GetAllAsync() => await _dbContext.Matches.ToListAsync();

        public async Task<IReadOnlyList<Match>> GetAllAsync(Expression<Func<Match, bool>> condition) =>
            await _dbContext.Matches.Where(condition).ToListAsync();

        public async Task<Match?> GetByIdAsync(Guid id) => await _dbContext.Matches.FindAsync(id);

        public async Task<IReadOnlyList<Match>> GetActiveMatchesForUserAsync(string userId)
        {
            var userGuid = Guid.Parse(userId);
            return await _dbContext.Matches
                .Where(m => (m.Player1Id == userGuid || m.Player2Id == userGuid) && m.Status != Domain.Enums.MatchStatus.Finished)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Match>> GetFinishedMatchesForUserAsync(string userId)
        {
            var userGuid = Guid.Parse(userId);
            return await _dbContext.Matches
                .Where(m => (m.Player1Id == userGuid || m.Player2Id == userGuid) && m.Status == Domain.Enums.MatchStatus.Finished)
                .OrderByDescending(m => m.FinishedAt)
                .ToListAsync();
        }

        public async Task<bool> HasActiveMatchBetweenUsersAsync(string player1Id, string player2Id)
        {
            var p1 = Guid.Parse(player1Id);
            var p2 = Guid.Parse(player2Id);
            return await _dbContext.Matches.AnyAsync(m =>
                ((m.Player1Id == p1 && m.Player2Id == p2) || (m.Player1Id == p2 && m.Player2Id == p1))
                && m.Status != Domain.Enums.MatchStatus.Finished);
        }
    }

    public class ShipRepository : IShipReadRepository, IShipWriteRepository
    {
        private readonly ApplicationDBContext _dbContext;
        public ShipRepository(ApplicationDBContext dbContext) => _dbContext = dbContext;

        public async Task CreateAsync(Ship entity)
        {
            await _dbContext.Ships.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Guid id, Action<Ship> UpdateAction)
        {
            var entity = await _dbContext.Ships.FindAsync(id);
            if (entity != null)
            {
                UpdateAction(entity);
                _dbContext.Update(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Ship entity) { _dbContext.Ships.Remove(entity); await _dbContext.SaveChangesAsync(); }
        public async Task<IReadOnlyList<Ship>> GetAllAsync() => await _dbContext.Ships.ToListAsync();
        public async Task<IReadOnlyList<Ship>> GetAllAsync(Expression<Func<Ship, bool>> condition) => await _dbContext.Ships.Where(condition).ToListAsync();
        public async Task<Ship?> GetByIdAsync(Guid id) => await _dbContext.Ships.FindAsync(id);

        public async Task<IReadOnlyList<Ship>> GetPlayerShipsInMatchAsync(Guid matchId, string playerId)
        {
            var pId = Guid.Parse(playerId);
            return await _dbContext.Ships.Where(s => s.MatchId == matchId && s.PlayerId == pId).ToListAsync();
        }
    }

    public class AttackRepository : IAttackReadRepository, IAttackWriteRepository
    {
        private readonly ApplicationDBContext _dbContext;
        public AttackRepository(ApplicationDBContext dbContext) => _dbContext = dbContext;

        public async Task CreateAsync(Attack entity)
        {
            await _dbContext.Attacks.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Guid id, Action<Attack> UpdateAction) { throw new NotImplementedException(); }
        public async Task DeleteAsync(Attack entity) { throw new NotImplementedException(); }
        public async Task<IReadOnlyList<Attack>> GetAllAsync() => await _dbContext.Attacks.ToListAsync();
        public async Task<IReadOnlyList<Attack>> GetAllAsync(Expression<Func<Attack, bool>> condition) => await _dbContext.Attacks.Where(condition).ToListAsync();
        public async Task<Attack?> GetByIdAsync(Guid id) => await _dbContext.Attacks.FindAsync(id);

        public async Task<bool> HasAttackedCoordinateAsync(Guid matchId, string attackerId, int x, int y)
        {
            var aId = Guid.Parse(attackerId);
            return await _dbContext.Attacks.AnyAsync(a => a.MatchId == matchId && a.AttakerId == aId && a.X == x && a.Y == y);
        }
    }
}