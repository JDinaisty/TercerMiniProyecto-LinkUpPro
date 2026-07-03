using Application.Interfaces.Repositories;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Persistence.Repositories
{
    public class CommentRepository : ICommentReadRepository, ICommentWriteRepository
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IMapper _mapper;

        public CommentRepository(ApplicationDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task CreateAsync(Comment entity)
        {
            await _dbContext.Comments.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task LogicalDeleteAsync(Guid commentId)
        {
            var entity = await _dbContext.Comments.FindAsync(commentId);
            if (entity != null)
            {
                entity.IsActive = false;
                _dbContext.Update(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Guid id, Action<Comment> UpdateAction)
        {
            var entity = await _dbContext.Comments.FindAsync(id);
            if (entity != null)
            {
                UpdateAction(entity);
                entity.IsEdited = true;
                _dbContext.Update(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Comment entity)
        {
            _dbContext.Comments.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<CommentReadDto>> GetMainCommentsByPostIdAsync(Guid postId)
        {
            return _mapper.Map<IReadOnlyList<CommentReadDto>>(await _dbContext.Comments
                .Where(c => c.PostId == postId && c.ParentCommentId == null && c.IsActive)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync());
        }

        public async Task<IReadOnlyList<CommentReadDto>> GetRepliesByParentIdAsync(Guid parentCommentId)
        {
            return _mapper.Map<IReadOnlyList<CommentReadDto>>(await _dbContext.Comments
                .Where(c => c.ParentCommentId == parentCommentId && c.IsActive)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync());
        }

        public async Task<IReadOnlyList<Comment>> GetAllAsync() => await _dbContext.Comments.Where(c => c.IsActive).ToListAsync();
        public async Task<IReadOnlyList<Comment>> GetAllAsync(Expression<Func<Comment, bool>> condition) => await _dbContext.Comments.Where(condition).ToListAsync();
        public async Task<Comment?> GetByIdAsync(Guid id) => await _dbContext.Comments.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
    }
}