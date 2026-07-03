using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Identity.Interfaces;
using Shared.DTOs;
using Shared.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
    public class PostService : IPostService
    {
        private readonly IPostReadRepository _postReadRepository;
        private readonly IPostWriteRepository _postWriteRepository;
        private readonly IFriendReadRepository _friendReadRepository;
        private readonly IAccountServiceForWebApp _accountService;

        public PostService(
            IPostReadRepository postReadRepository,
            IPostWriteRepository postWriteRepository,
            IFriendReadRepository friendReadRepository,
            IAccountServiceForWebApp accountService)
        {
            _postReadRepository = postReadRepository;
            _postWriteRepository = postWriteRepository;
            _friendReadRepository = friendReadRepository;
            _accountService = accountService;
        }

        public async Task Create(PostWriteDto dto)
        {
            // Validamos tipo de contenido basado en lo que envió el usuario
            var contentType = !string.IsNullOrEmpty(dto.YoutubeVideoUrl) ? ContentType.YoutubeVideo : ContentType.Img;
            var contentUrl = contentType == ContentType.YoutubeVideo ? dto.YoutubeVideoUrl : dto.ImagePath;

            var post = new Post
            {
                Id = Guid.NewGuid(),
                UserId = dto.UserId,
                Content = dto.Content,
                Type = contentType,
                ContentUrl = contentUrl,
                Privacy = dto.Privacy,
                AllowComments = dto.AllowComments,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _postWriteRepository.CreateAsync(post);
        }

        public async Task<IReadOnlyList<PostReadDto>> GetFeedAsync(string userId)
        {
            // 1. Obtener IDs de amigos
            var friendIds = await _friendReadRepository.GetActiveFriendIdsAsync(userId);

            // 2. Obtener las entidades Post
            var posts = await _postReadRepository.GetFeedForUserAsync(userId, friendIds);

            // 3. Mapear a DTO llenando los datos del autor desde Identity
            return await MapPostsToDtosAsync(posts);
        }

        public async Task<IReadOnlyList<PostReadDto>> GetUserPostsAsync(string userId, string requesterId)
        {
            var posts = await _postReadRepository.GetByUserIdAsync(userId);

            // Lógica de privacidad: Si no son amigos y no es mi propio perfil, filtro solo públicos (o oculto los FriendsOnly)
            if (userId != requesterId)
            {
                var areFriends = await _friendReadRepository.GetFriendshipBetweenUsersAsync(userId, requesterId);
                if (areFriends == null)
                {
                    // Si tienes posts públicos en un futuro, filtrarías aquí.
                    // Como solo tienes FriendsOnly o OnlyMe, si no son amigos devolvemos vacío.
                    return new List<PostReadDto>();
                }

                // Si son amigos, excluimos los "OnlyMe"
                posts = posts.Where(p => p.Privacy != PrivacyLevel.OnlyMe).ToList();
            }

            return await MapPostsToDtosAsync(posts);
        }

        public async Task Update(Guid id, PostWriteDto dto)
        {
            var contentType = !string.IsNullOrEmpty(dto.YoutubeVideoUrl) ? ContentType.YoutubeVideo : ContentType.Img;
            var contentUrl = contentType == ContentType.YoutubeVideo ? dto.YoutubeVideoUrl : dto.ImagePath;

            await _postWriteRepository.UpdateAsync(id, p =>
            {
                p.Content = dto.Content;
                p.Type = contentType;
                p.ContentUrl = contentUrl;
                p.Privacy = dto.Privacy;
                p.AllowComments = dto.AllowComments;
            });
        }

        public async Task Activate(Guid id) { } // No requerido para Posts usualmente

        public async Task Desactivate(Guid id)
        {
            await _postWriteRepository.LogicalDeleteAsync(id);
        }

        public async Task<IReadOnlyList<PostReadDto>> GetAllAsync()
        {
            var posts = await _postReadRepository.GetAllAsync();
            return await MapPostsToDtosAsync(posts);
        }

        public async Task<PostReadDto> GetByIdAsync(Guid id)
        {
            var post = await _postReadRepository.GetByIdAsync(id);
            if (post == null) return null;

            var dtos = await MapPostsToDtosAsync(new List<Post> { post });
            return dtos.FirstOrDefault();
        }

        // Método Helper privado para mapear y llenar datos de Identity
        private async Task<List<PostReadDto>> MapPostsToDtosAsync(IEnumerable<Post> posts)
        {
            var result = new List<PostReadDto>();
            foreach (var post in posts)
            {
                var author = await _accountService.GetByIdAsync(post.UserId);

                int likes = post.Reactions?.Count(r => r.Type == ReactionType.Like) ?? 0;
                int dislikes = post.Reactions?.Count(r => r.Type == ReactionType.Dislike) ?? 0;
                int commentsCount = post.Comments?.Count ?? 0;

                result.Add(new PostReadDto(
                    post.Id,
                    post.UserId,
                    author != null ? $"{author.Name} {author.LastName}" : "Usuario Desconocido",
                    author?.UserName ?? "",
                    author?.ProfilePicturePath,
                    post.Content,
                    post.Type,

                    // SOLUCIÓN: Usamos ContentUrl condicionalmente dependiendo del Type
                    post.Type == ContentType.YoutubeVideo ? post.ContentUrl : null, // Para YoutubeVideoUrl
                    post.Type == ContentType.Img ? post.ContentUrl : null,          // Para ImagePath

                    post.Privacy,
                    post.AllowComments,
                    post.IsEdited,
                    post.CreatedAt,
                    likes,
                    dislikes,
                    commentsCount
                ));
            }
            return result;
        }
    }
}