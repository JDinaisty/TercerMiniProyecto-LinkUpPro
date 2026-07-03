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

namespace Infrastructure.Persistence.Repositories
{
    public class FriendRequestRepository : IFriendRequestReadRepository, IFriendRequestWriteRepository
    {
        private readonly ApplicationDBContext _dbContext;

        public FriendRequestRepository(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ==========================================
        // ESCRITURA (WRITE)
        // ==========================================

        public async Task CreateAsync(FriendRequest entity)
        {
            await _dbContext.FriendRequests.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Guid id, Action<FriendRequest> UpdateAction)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                // Aplicamos las modificaciones recibidas
                UpdateAction(entity);

                // Asumo que tu BaseEntity tiene esta propiedad
                entity.UpdatedAt = DateTime.UtcNow; 

                _dbContext.FriendRequests.Update(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(FriendRequest entity)
        {
            _dbContext.FriendRequests.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        // ==========================================
        // LECTURA (READ) GENÉRICA
        // ==========================================

        public async Task<IReadOnlyList<FriendRequest>> GetAllAsync()
        {
            // Asumiendo que heredan IsActive de BaseEntity
            return await _dbContext.FriendRequests
                .Where(fr => fr.IsActive)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<FriendRequest>> GetAllAsync(Expression<Func<FriendRequest, bool>> condition)
        {
            return await _dbContext.FriendRequests
                .Where(fr => fr.IsActive)
                .Where(condition)
                .ToListAsync();
        }

        public async Task<FriendRequest?> GetByIdAsync(Guid id)
        {
            return await _dbContext.FriendRequests
                .FirstOrDefaultAsync(fr => fr.Id == id && fr.IsActive);
        }

        // ==========================================
        // LECTURA (READ) ESPECÍFICA DE NEGOCIO
        // ==========================================

        public async Task<int> GetPendingCountAsync(string receiverId)
        {
            Guid receiverGuid = Guid.Parse(receiverId);

            // Requerimiento: Incluir únicamente solicitudes recibidas, en espera y no canceladas.
            return await _dbContext.FriendRequests
                .CountAsync(fr => fr.IsActive &&
                                  fr.ReceverId == receiverGuid &&
                                  fr.Status == FriendShipRequestStatus.Pending);
        }

        // CORRECCIÓN: Devuelve IReadOnlyList<FriendRequest>, NO un DTO
        public async Task<IReadOnlyList<FriendRequest>> GetPendingRequestsForUserAsync(string receiverId)
        {
            Guid receiverGuid = Guid.Parse(receiverId);

            return await _dbContext.FriendRequests
                .Where(fr => fr.IsActive &&
                             fr.ReceverId == receiverGuid &&
                             fr.Status == FriendShipRequestStatus.Pending)
                .OrderByDescending(fr => fr.CreatedAt) // Orden cronológico (Más recientes primero)
                .ToListAsync();
        }

        public async Task<bool> HasPendingRequestBetweenUsersAsync(string userId1, string userId2)
        {
            Guid userGuid1 = Guid.Parse(userId1);
            Guid userGuid2 = Guid.Parse(userId2);

            // Verifica si existe una solicitud pendiente en *cualquier* dirección
            // Esto es crucial para prevenir solicitudes duplicadas.
            return await _dbContext.FriendRequests
                .AnyAsync(fr => fr.IsActive &&
                                fr.Status == FriendShipRequestStatus.Pending &&
                                ((fr.SenderId == userGuid1 && fr.ReceverId == userGuid2) ||
                                 (fr.SenderId == userGuid2 && fr.ReceverId == userGuid1)));
        }

        // CORRECCIÓN: Devuelve IReadOnlyList<FriendRequest>, NO un DTO.
        // Además, se terminó el query que estaba incompleto.
        public async Task<IReadOnlyList<FriendRequest>> GetSentRequestsForUserAsync(string userId)
        {
            Guid senderGuid = Guid.Parse(userId);

            return await _dbContext.FriendRequests
                .Where(fr => fr.IsActive &&
                             fr.SenderId == senderGuid &&
                             fr.IsVisibleForSender) // Fundamental: Filtramos las que el usuario ocultó de su historial
                .OrderByDescending(fr => fr.CreatedAt)
                .ToListAsync();
        }
    }
}