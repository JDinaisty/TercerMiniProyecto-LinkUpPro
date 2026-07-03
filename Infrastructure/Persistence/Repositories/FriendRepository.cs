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
    public class FriendRepository : IFriendReadRepository, IFriendWriteRepository
    {
        private readonly ApplicationDBContext _context;

        public FriendRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Friendship entity)
        {
            await _context.Friendships.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<string>> GetActiveFriendIdsAsync(string userId)
        {
            var friends = await _context.Friendships
                .Where(f => (f.UserId.ToString() == userId || f.FriendId.ToString() == userId)
                            && f.Status == Domain.Enums.FriendShipRequestStatus.Accepted)
                .Select(f => f.UserId.ToString() == userId ? f.FriendId.ToString() : f.UserId.ToString())
                .ToListAsync();

            return friends;
        }

        public async Task<IReadOnlyList<Friendship>> GetAllAsync()
        {
            return await _context.Friendships.ToListAsync();
        }

        public async Task<IReadOnlyList<Friendship>> GetAllAsync(Expression<Func<Friendship, bool>> condition)
        {
            return await _context.Friendships.Where(condition).ToListAsync();
        }

        public async Task<Friendship?> GetByIdAsync(Guid id)
        {
            return await _context.Friendships.FindAsync(id);
        }

        public async Task<Friendship?> GetFriendshipBetweenUsersAsync(string userId1, string userId2)
        {
            return await _context.Friendships
                .FirstOrDefaultAsync(f =>
                    (f.UserId.ToString() == userId1 && f.FriendId.ToString() == userId2) ||
                    (f.UserId.ToString() == userId2 && f.FriendId.ToString() == userId1));
        }

        public async Task<bool> HasActiveFriendshipAsync(string userId1, string userId2)
        {
            return await _context.Friendships
                .AnyAsync(f =>
                    ((f.UserId.ToString() == userId1 && f.FriendId.ToString() == userId2) ||
                     (f.UserId.ToString() == userId2 && f.FriendId.ToString() == userId1)) &&
                    f.Status == Domain.Enums.FriendShipRequestStatus.Accepted);
        }

        public async Task UpdateAsync(Guid id, Action<Friendship> updateAction)
        {
            var entity = await _context.Friendships.FindAsync(id);
            if (entity != null)
            {
                updateAction(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}