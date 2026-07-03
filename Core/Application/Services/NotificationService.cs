using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Domain.Enums;
using Shared.DTOs;
using Identity.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.ViewModels;
using AutoMapper;

namespace Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationReadRepository _readRepo;
        private readonly INotificationWriteRepository _writeRepo;
        private readonly IFriendshipService _friendshipService; // 🧅 Refactorizado: Capa de servicio Onion integrada
        private readonly IPostService _postService;
        private readonly IMapper _mapper;
        private readonly IAccountServiceForWebApp _accountService;

        public NotificationService(
            INotificationReadRepository readRepo,
            INotificationWriteRepository writeRepo,
            IFriendshipService friendshipService,
            IPostService postService,
            IAccountServiceForWebApp accountService,
            IMapper mapper)
        {
            _readRepo = readRepo;
            _writeRepo = writeRepo;
            _postService = postService;
            _friendshipService = friendshipService;
            _accountService = accountService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<NotificationVM>> GetAllForUserAsync(string userId)
        {
            var notifications = await _readRepo.GetAllAsync(n => n.ReceiverId == userId);
            var ordered = notifications.OrderByDescending(n => n.CreatedAt).ToList();

            var dtos = new List<NotificationReadDto>();

            foreach (var n in ordered)
            {
                // Obtenemos los datos del usuario que generó la acción
                var actor = await _accountService.GetByIdAsync(Guid.Parse(n.TriggerUserId));
                if (actor == null) continue;

                string message = n.Type switch
                {
                    NotificationType.Comment => $"{actor.UserName} comentó tu publicación.",
                    NotificationType.Reply => $"{actor.UserName} respondió tu comentario.",
                    NotificationType.Reaction => $"{actor.UserName} reaccionó con una reacción a tu publicación.",
                    NotificationType.ReactionChange => $"{actor.UserName} cambió su reacción en tu publicación.",
                    _ => $"{actor.UserName} interactuó contigo."
                };

                dtos.Add(new NotificationReadDto(
                    n.Id,
                    actor.UserName,
                    actor.ProfilePicturePath,
                    n.Type,
                    message,
                    n.ContentId,
                    n.IsRead,
                    n.CreatedAt
                ));
            }

            var enumerable = _mapper.Map<IEnumerable<NotificationVM>>(dtos);

            return enumerable;
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _readRepo.GetUnreadCountAsync(userId);
        }

        public async Task MarkAsReadAsync(Guid notificationId, string userId)
        {
            var notification = await _readRepo.GetByIdAsync(notificationId);
            if (notification != null && notification.ReceiverId == userId)
            {
                await _writeRepo.UpdateAsync(notificationId, n =>
                {
                    n.IsRead = true;
                    n.ReadAt = DateTime.UtcNow;
                });
            }
        }

        public async Task CreateNotificationAsync(string receiverId, string triggerUserId, NotificationType type, Guid contentId)
        {
            // Regla de negocio: Si el destinatario y el usuario que realiza la acción son la misma persona, no debe generarse la notificación.
            if (receiverId == triggerUserId)
            {
                return;
            }

            var notification = new Notification
            {
                Id = Guid.NewGuid(),
                ReceiverId = receiverId,
                TriggerUserId = triggerUserId,
                Type = type,
                ContentId = contentId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            await _writeRepo.CreateAsync(notification);
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            await _writeRepo.MarkAllAsReadAsync(userId);
        }

        // 1. Obtener una notificación específica validando que pertenezca al usuario autenticado
        public async Task<NotificationReadDto?> GetByIdAndUserAsync(Guid id, string userId)
        {
            var n = await _readRepo.GetByIdAsync(id);
            if (n == null || n.ReceiverId != userId) return null;

            var actor = await _accountService.GetByIdAsync(Guid.Parse(n.TriggerUserId));
            string actorName = actor?.UserName ?? "Usuario";
            string actorPic = actor?.ProfilePicturePath ?? string.Empty;

            return new NotificationReadDto(
                n.Id,
                actorName,
                actorPic,
                n.Type,
                string.Empty, // No se necesita el mensaje completo para la redirección
                n.ContentId,
                n.IsRead,
                n.CreatedAt
            );
        }

        // 2. LÓGICA DE VALIDACIÓN EN EL SERVIDOR (Requerimiento de LinkUp Pro)
        public async Task<bool> ValidatePostAccessAsync(Guid postId, string userId)
        {
            try
            {
                // A) Intentar obtener el post mediante el servicio de negocio.
                // Si el post fue eliminado (lógica o físicamente) o no existe, el servicio devolverá null.
                var post = await _postService.GetByIdAsync(postId);
                if (post == null)
                {
                    return false;
                }

                // B) Si el usuario autenticado es el propio autor del post, el acceso está garantizado siempre
                // Convertimos el UserId a string para comparar cadenas limpiamente
                if (post.UserId.ToString() == userId)
                {
                    return true;
                }

                // C) 🧅 SOLUCIÓN ONION: Si el autor es otra persona, validamos la amistad consumiendo el servicio de negocio.
                // Obtenemos los amigos activos del usuario logueado.
                var activeFriends = await _friendshipService.GetActiveFriendsAsync(userId);

                if (activeFriends == null || !activeFriends.Any())
                {
                    return false;
                }

                // Verificamos si el ID del autor del post se encuentra dentro de la lista de amigos vigentes del usuario
                bool friendshipExists = activeFriends.Any(f => f.id.ToString() == post.UserId.ToString());

                if (friendshipExists)
                {
                    if(post.Privacy == PrivacyLevel.FriendsOnly)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false; // Ante cualquier inconsistencia técnica, bloqueamos el acceso por seguridad
            }
        }

        // Métodos base no utilizados directamente pero requeridos por la interfaz
        public Task<IReadOnlyList<NotificationReadDto>> GetAllAsync() => throw new NotImplementedException();
        public Task<NotificationReadDto> GetByIdAsync(Guid id) => throw new NotImplementedException();
    }
}
