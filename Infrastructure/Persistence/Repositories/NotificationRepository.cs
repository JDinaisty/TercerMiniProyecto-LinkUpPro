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
    public class NotificationRepository : INotificationReadRepository, INotificationWriteRepository
    {
        private readonly ApplicationDBContext _dbContext;
        public NotificationRepository(ApplicationDBContext dbContext) => _dbContext = dbContext;

        public async Task CreateAsync(Notification entity)
        {
            await _dbContext.Notifications.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Guid id, Action<Notification> updateAction)
        {
            var entity = await _dbContext.Notifications.FindAsync(id);
            if (entity != null)
            {
                updateAction(entity);
                _dbContext.Update(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Notification entity)
        {
            _dbContext.Notifications.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Notification>> GetAllAsync() => await _dbContext.Notifications.ToListAsync();

        public async Task<IReadOnlyList<Notification>> GetAllAsync(Expression<Func<Notification, bool>> condition) =>
            await _dbContext.Notifications.Where(condition).ToListAsync();

        public async Task<Notification?> GetByIdAsync(Guid id) => await _dbContext.Notifications.FindAsync(id);

        public async Task<IReadOnlyList<Notification>> GetUnreadNotificationsAsync(string userId) =>
            await _dbContext.Notifications
                .Where(n => n.ReceiverId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

        public async Task<int> GetUnreadCountAsync(string userId) =>
            await _dbContext.Notifications.CountAsync(n => n.ReceiverId == userId && !n.IsRead);

        public async Task MarkAllAsReadAsync(string userId)
        {
            var unread = await _dbContext.Notifications.Where(n => n.ReceiverId == userId && !n.IsRead).ToListAsync();
            foreach (var n in unread)
            {
                n.IsRead = true;
                n.ReadAt = DateTime.UtcNow;
            }
            _dbContext.Notifications.UpdateRange(unread);
            await _dbContext.SaveChangesAsync();
        }
    }
}