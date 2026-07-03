using Application.Interfaces.Services;
using Application.ViewModels;
using AutoMapper;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IPostService _postService;
        private readonly IReactionService _reactionService;
        private readonly IAlmacenamientoService _almacenamientoService;
        private readonly ICommentService _commentService;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public HomeController(
            IPostService postService, IReactionService reactionService, ICommentService commentService,
            INotificationService notificationService, IAlmacenamientoService almacenamientoService, IMapper mapper)
        {
            _postService = postService; _reactionService = reactionService; _almacenamientoService = almacenamientoService;
            _notificationService = notificationService; _commentService = commentService; _mapper = mapper;
        }

        public async Task<IActionResult> Index(
            string searchText = null, string contentType = null, string editState = null,
            DateTime? dateFrom = null, DateTime? dateTo = null, Guid? postId = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");

            if (dateFrom.HasValue && dateTo.HasValue && dateFrom > dateTo)
            {
                TempData["DateError"] = "La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.";
                return RedirectToAction(nameof(Index));
            }

            var feedDtos = await _postService.GetUserPostsAsync(userId, userId);

            if (postId.HasValue)
            {
                feedDtos = feedDtos.Where(p => p.id == postId.Value).ToList();
                if (!feedDtos.Any())
                {
                    TempData["DateError"] = "El contenido relacionado con esta notificación ya no se encuentra disponible para usted.";
                    return RedirectToAction(nameof(Index));
                }
            }

            if (dateFrom.HasValue) feedDtos = feedDtos.Where(p => p.CreatedAt.Date >= dateFrom.Value.Date).ToList();
            if (dateTo.HasValue) feedDtos = feedDtos.Where(p => p.CreatedAt.Date <= dateTo.Value.Date).ToList();

            var feedViewModels = _mapper.Map<List<PostViewModel>>(feedDtos);

            if (!string.IsNullOrEmpty(searchText))
                feedViewModels = feedViewModels.Where(p => p.Content != null && p.Content.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(contentType))
            {
                if (contentType == "YoutubeVideo") feedViewModels = feedViewModels.Where(p => p.IsVideoPost == true).ToList();
                else if (contentType == "Img") feedViewModels = feedViewModels.Where(p => p.IsVideoPost == false).ToList();
            }

            if (!string.IsNullOrEmpty(editState))
            {
                bool lookForEdited = editState == "Edited";
                feedViewModels = feedViewModels.Where(p => p.IsEdited == lookForEdited).ToList();
            }

            // CORRECCIÓN: Ahora solo llamamos GetCommentsByPostIdAsync. Él se encarga de armar el árbol de respuestas.
            foreach (var post in feedViewModels)
            {
                post.CurrentUserId = userId;
                post.RecentComments = await _commentService.GetCommentsByPostIdAsync(post.Id);
            }

            return View(feedViewModels);
        }

        public async Task<IActionResult> GoToPost(Guid postId)
        {
            return RedirectToAction(nameof(Index), new { postId = postId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(Guid postId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var post = await _postService.GetByIdAsync(postId);
            if (post != null && post.UserId.ToString() == userId)
                await _postService.Desactivate(postId);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleReaction(Guid postId, ReactionType reactionType)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var reaction = await _reactionService.ToggleReactionAsync(postId, userId, reactionType);
            var post = await _postService.GetByIdAsync(postId);

            if (reaction)
                await _notificationService.CreateNotificationAsync(post.UserId.ToString(), userId, NotificationType.Reaction, postId);
            else
                await _notificationService.CreateNotificationAsync(post.UserId.ToString(), userId, NotificationType.ReactionChange, postId);

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(Guid postId, string content, Guid? parentCommentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrWhiteSpace(content))
            {
                var dto = new CommentWriteDto { PostId = postId, Content = content, ParentCommentId = parentCommentId, UserId = Guid.Parse(userId) };
                await _commentService.Create(dto);
            }

            var post = await _postService.GetByIdAsync(postId);
            await _notificationService.CreateNotificationAsync(post.UserId.ToString(), userId, NotificationType.Comment, postId);

            return Redirect(Request.Headers["Referer"].ToString());
        }

        // ===============================================
        // MÉTODOS AÑADIDOS PARA EDITAR Y ELIMINAR COMENTARIO
        // ===============================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(Guid commentId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var comment = await _commentService.GetByIdAsync(commentId);

            if (comment != null && comment.AuthorId.ToString() == userId)
            {
                // El servicio se encarga del borrado lógico
                await _commentService.Desactivate(commentId);
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> EditComment(Guid id)
        {
            var commentDto = await _commentService.GetByIdAsync(id);
            if (commentDto == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (commentDto.AuthorId.ToString() != userId) return RedirectToAction("AccessDenied", "Account");

            var vm = new CommentViewModel
            {
                Id = commentDto.id,
                Content = commentDto.Content
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditComment(Guid id, string content)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var commentDto = await _commentService.GetByIdAsync(id);

            if (commentDto != null && commentDto.AuthorId.ToString() == userId && !string.IsNullOrWhiteSpace(content))
            {
                await _commentService.Update(id, new CommentWriteDto { Content = content });
            }

            return RedirectToAction(nameof(Index));
        }

        // ===============================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(PostWriteDto dto, IFormFile ImageFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            dto.UserId = Guid.Parse(userId);

            if (dto.Type == ContentType.Img)
            {
                if (ImageFile == null || ImageFile.Length == 0) return RedirectToAction(nameof(Index));
                if (ImageFile.Length > 5 * 1024 * 1024) return RedirectToAction(nameof(Index));
                dto.ImagePath = await _almacenamientoService.GuardarArchivoLocalAsync(ImageFile, "Posts");
            }
            await _postService.Create(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePost(PostWriteDto dto, IFormFile? ImageFile, string postId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            dto.UserId = Guid.Parse(userId);
            var post = await _postService.GetByIdAsync(Guid.Parse(postId));

            if (dto.Type == ContentType.Img)
            {
                if (ImageFile == null || ImageFile.Length == 0) dto.ImagePath = post.ImagePath;
                else
                {
                    if (ImageFile.Length > 5 * 1024 * 1024) return RedirectToAction(nameof(Index));
                    dto.ImagePath = await _almacenamientoService.GuardarArchivoLocalAsync(ImageFile, "Posts");
                }
            }
            await _postService.Update(post.id, dto);
            return RedirectToAction(nameof(Index));
        }
    }
}