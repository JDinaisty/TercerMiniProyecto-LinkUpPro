using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Identity.Interfaces;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ReactionService : IReactionService
    {
        private readonly IReactionReadRepository _reactionReadRepository;
        private readonly IReactionWriteRepository _reactionWriteRepository;

        public ReactionService(IReactionReadRepository reactionReadRepo, IReactionWriteRepository reactionWriteRepo)
        {
            _reactionReadRepository = reactionReadRepo;
            _reactionWriteRepository = reactionWriteRepo;
        }

        public async Task<bool> ToggleReactionAsync(Guid postId, string userId, ReactionType reactionType)
        {
            var existingReaction = await _reactionReadRepository.GetUserReactionToPostAsync(postId, userId);

            if (existingReaction != null)
            {
                if (existingReaction.Type == reactionType)
                {
                    // Si ya le dio al MISMO botón (ej. doble like), lo quitamos
                    await _reactionWriteRepository.HardDeleteAsync(existingReaction);
                    return false;
                }
                else
                {
                    // Si cambió de Like a Dislike (o viceversa), lo actualizamos
                    await _reactionWriteRepository.UpdateAsync(existingReaction.Id, r => r.Type = reactionType);
                    return false;
                }
            }
            else
            {
                // No existía, lo creamos
                await _reactionWriteRepository.CreateAsync(new Reaction
                {
                    Id = Guid.NewGuid(),
                    PostId = postId,
                    UserId = Guid.Parse(userId),
                    Type = reactionType,
                    CreatedAt = DateTime.UtcNow
                });

                return true;
            }
        }

        public async Task RemoveReactionAsync(Guid postId, string userId)
        {
            var existing = await _reactionReadRepository.GetUserReactionToPostAsync(postId, userId);
            if (existing != null) await _reactionWriteRepository.HardDeleteAsync(existing);
        }

        public Task<IReadOnlyList<ReactionReadDto>> GetAllAsync() => throw new NotImplementedException();
        public Task<ReactionReadDto> GetByIdAsync(Guid id) => throw new NotImplementedException();
    }

}