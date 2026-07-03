using Application.Interfaces.Services;
using Application.ViewModels;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    [Authorize] // 🔒 SEGURIDAD: Protege la ruta completa a nivel de clase
    public class FriendsController : Controller
    {
        private readonly IFriendshipService _friendshipService; 
        private readonly IPostService _postService;
        private readonly ICommentService _commentService; // <-- AÑADIDO: Servicio de comentarios
        private readonly IMapper _mapper;

        public FriendsController(
            IFriendshipService friendshipService,
            IPostService postService,
            ICommentService commentService, // <-- AÑADIDO
            IMapper mapper)
        {
            _friendshipService = friendshipService;
            _postService = postService;
            _commentService = commentService; // <-- AÑADIDO
            _mapper = mapper;
        }

        // GET: /Friends/Index
        public async Task<IActionResult> Index(string activeTab = "posts", string friendId = null, string searchText = null, string friendSearch = null, Guid? postId = null)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 🔒 SEGURIDAD: Redirigir al login si se perdió la sesión o el Claim
            if (string.IsNullOrEmpty(currentUserId))
            {
                return RedirectToAction("Login", "Account");
            }

            // 1. Obtener la lista de amigos enriquecida desde el servicio (Onion Layer)
            var activeFriendsDtos = await _friendshipService.GetActiveFriendsAsync(currentUserId);

            // 🔒 SEGURIDAD: Protección contra manipulación de URL
            if (!string.IsNullOrEmpty(friendId) && (activeFriendsDtos == null || !activeFriendsDtos.Any(f => f.id.ToString() == friendId)))
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            // 2. Mapear los DTOs de amigos
            var mappedFriendsList = _mapper.Map<List<FriendItemVM>>(activeFriendsDtos);

            var vm = new FriendsIndexVM
            {
                ActiveTab = activeTab,
                FriendSearch = friendSearch,
                FriendId = friendId,
                SearchText = searchText,
                TotalFriendsCount = activeFriendsDtos != null ? activeFriendsDtos.Count : 0,
                FriendsList = mappedFriendsList, 
                ActiveFriendsDropdown = mappedFriendsList, 
                FriendsPosts = new List<PostViewModel>()
            };

            // 3. Carga y filtrado lógico de las publicaciones del Feed
            if (activeTab == "posts")
            {
                var feedDtos = await _postService.GetFeedAsync(currentUserId);
                var feedVMs = _mapper.Map<List<PostViewModel>>(feedDtos);

                // Regla: No ver publicaciones propias en la pestaña de Amigos
                feedVMs = feedVMs.Where(p => p.AuthorId != Guid.Parse(currentUserId)).ToList();

                // Filtro A: Por un amigo específico
                if (!string.IsNullOrEmpty(friendId))
                {
                    feedVMs = feedVMs.Where(p => p.AuthorId == Guid.Parse(friendId)).ToList();
                }

                // Filtro B: Por texto
                if (!string.IsNullOrEmpty(searchText))
                {
                    feedVMs = feedVMs.Where(p => p.Content.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                if (postId.HasValue)
                {
                    feedVMs = feedVMs.Where(p => p.Id == postId.Value).ToList();

                    // Regla de rúbrica: Validar existencia y disponibilidad
                    if (!feedDtos.Any())
                    {
                        TempData["DateError"] = "El contenido relacionado con esta notificación ya no se encuentra disponible para usted.";
                        return RedirectToAction(nameof(Index)); // Recarga la vista general sin el postId
                    }
                }

                foreach (var post in feedVMs)
                {
                    post.CurrentUserId = currentUserId;
                    post.RecentComments = await _commentService.GetCommentsByPostIdAsync(post.Id);
                }

                vm.FriendsPosts = feedVMs;
                vm.AvailablePostsCount = feedVMs.Count;
            }

            // 4. Filtro C: Buscador de amigos en la pestaña del listado general
            if (!string.IsNullOrWhiteSpace(friendSearch))
            {
                var term = friendSearch.ToLower();
                vm.FriendsList = vm.FriendsList.Where(f =>
                    f.FullName.ToLower().Contains(term) ||
                    f.UserName.ToLower().Contains(term)).ToList();
            }

            return View(vm);
        }

        // POST: /Friends/DeleteFriend
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFriend(string friendId)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId) || string.IsNullOrEmpty(friendId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                await _friendshipService.RemoveFriendAsync(currentUserId, friendId);
                TempData["SuccessMessage"] = "La relación de amistad ha sido eliminada correctamente.";
            }
            catch (InvalidOperationException)
            {
                return RedirectToAction("AccessDenied", "Account");
            }

            return RedirectToAction(nameof(Index), new { activeTab = "list" });
        }
    }
}