using Application.Interfaces.Repositories;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    // CORRECCIÓN: El repositorio ya NO usa UserManager ni IMapper. Solo DbContext.
    public class PostRepository : IPostReadRepository, IPostWriteRepository
    {
        private readonly ApplicationDBContext _dbContext;

        public PostRepository(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ==========================================
        // MÉTODOS DE ESCRITURA (Write Repository)
        // ==========================================
        public async Task CreateAsync(Post entity)
        {
            await _dbContext.Set<Post>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task LogicalDeleteAsync(Guid postId)
        {
            var entity = await _dbContext.Set<Post>().FirstOrDefaultAsync(x => x.Id == postId);
            if (entity != null)
            {
                // CORRECCIÓN: Borrado lógico, no físico (Remove)
                entity.IsActive = false; 
                _dbContext.Update(entity);
                await _dbContext.SaveChangesAsync();
            } 
        }

        public async Task UpdateAsync(Guid postId, Action<Post> UpdateAction)
        {
            var entity = await _dbContext.Set<Post>().FirstOrDefaultAsync(x => x.Id == postId);
            if (entity != null)
            {
                UpdateAction(entity);
                entity.IsEdited = true; // Marcamos que fue editado
                entity.UpdatedAt = DateTime.UtcNow;
                _dbContext.Update(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Post entity)
        {
            _dbContext.Set<Post>().Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        // ==========================================
        // MÉTODOS DE LECTURA (Read Repository)
        // ==========================================
        public async Task<IReadOnlyList<Post>> GetFeedForUserAsync(string userId, List<string> activeFriendIds)
        {
            Guid userGuid = Guid.Parse(userId);
            var friendGuids = activeFriendIds.Select(Guid.Parse).ToList();

            return await _dbContext.Set<Post>()
                .Include(p => p.Comments.Where(c => c.IsActive))
                .Include(p => p.Reactions)
                .Where(p => p.IsActive)
                .Where(p => p.UserId == userGuid ||
                           (friendGuids.Contains(p.UserId) && p.Privacy == PrivacyLevel.FriendsOnly))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Post>> GetByUserIdAsync(string userId)
        {
            Guid userGuid = Guid.Parse(userId);
            return await _dbContext.Set<Post>()
                .Include(p => p.Comments.Where(c => c.IsActive))
                .Include(p => p.Reactions)
                .Where(p => p.IsActive && p.UserId == userGuid)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Post>> GetAllAsync()
        {
            return await _dbContext.Set<Post>().Where(p => p.IsActive).ToListAsync();
        }

        public async Task<IReadOnlyList<Post>> GetAllAsync(Expression<Func<Post, bool>> condition)
        {
            return await _dbContext.Set<Post>().Where(condition).ToListAsync();
        }

        public async Task<Post?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Post>()
                .Include(p => p.Comments.Where(c => c.IsActive))
                .Include(p => p.Reactions)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }
    }
}