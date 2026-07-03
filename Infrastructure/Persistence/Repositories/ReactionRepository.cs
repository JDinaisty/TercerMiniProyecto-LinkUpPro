using Application.Interfaces.Repositories;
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
    public class ReactionRepository : IReactionReadRepository, IReactionWriteRepository
    {
        private readonly ApplicationDBContext _dbContext;

        public ReactionRepository(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task CreateAsync(Reaction entity)
        {
            await _dbContext.Reactions.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task HardDeleteAsync(Reaction reaction)
        {
            _dbContext.Reactions.Remove(reaction);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Guid id, Action<Reaction> UpdateAction)
        {
            var entity = await _dbContext.Reactions.FindAsync(id);
            if (entity != null)
            {
                UpdateAction(entity);
                _dbContext.Update(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Reaction entity)
        {
            await HardDeleteAsync(entity);
        }

        public async Task<Reaction?> GetUserReactionToPostAsync(Guid postId, string userId)
        {
            Guid userGuid = Guid.Parse(userId);
            return await _dbContext.Reactions
                .FirstOrDefaultAsync(r => r.PostId == postId && r.UserId == userGuid);
        }

        public async Task<IReadOnlyList<Reaction>> GetAllAsync() => await _dbContext.Reactions.ToListAsync();
        public async Task<IReadOnlyList<Reaction>> GetAllAsync(Expression<Func<Reaction, bool>> condition) => await _dbContext.Reactions.Where(condition).ToListAsync();
        public async Task<Reaction?> GetByIdAsync(Guid id) => await _dbContext.Reactions.FindAsync(id);
    }
}