using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace WebApp.Controllers
{
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly IPostService _postService;

        public NotificationController(INotificationService notificationService, IPostService postService)
        {
            _notificationService = notificationService;
            _postService = postService;
        }

        // GET: /Notification/
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var notifications = await _notificationService.GetAllForUserAsync(userId);

            return View(notifications);
        }

        // POST: /Notification/MarkAsRead
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _notificationService.MarkAsReadAsync(id, userId);

            // Regresamos a la página anterior de forma fluida
            return Redirect(Request.Headers["Referer"].ToString());
        }

        // POST: /Notification/MarkAllAsRead
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _notificationService.MarkAllAsReadAsync(userId);

            // Redirigimos al listado de notificaciones
            return RedirectToAction(nameof(Index));
        }

        // GET: /Notification/GoToPost/{id}
        [HttpGet]
        public async Task<IActionResult> GoToPost(Guid id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Buscamos la notificación de forma segura
            var notification = await _notificationService.GetByIdAndUserAsync(id, userId);
            if (notification == null || notification.ReferenceId.ToString() == null) // Ajusta según la propiedad de tu DTO (en tu record usas id o ContentId)
            {
                TempData["ErrorMessage"] = "El contenido relacionado con esta notificación ya no se encuentra disponible para usted.";
                return RedirectToAction(nameof(Index));
            }

            // Usamos n.ReceiverId o el campo donde guardes el id del Post (ContentId)
            Guid postId = notification.ReferenceId;
            var post = await _postService.GetByIdAsync(postId);

            if (postId.ToString() == null)
            {
                TempData["ErrorMessage"] = "El contenido relacionado con esta notificación ya no se encuentra disponible para usted.";
                return RedirectToAction(nameof(Index));
            }

            // 2. Marcar como leída de manera automática al ser seleccionada
            if (!notification.IsRead)
            {
                await _notificationService.MarkAsReadAsync(id, userId);
            }


            // 3. Evaluar reglas de negocio en servidor (¿Sigue existiendo el post? ¿Siguen siendo amigos?)
            bool hasAccess = await _notificationService.ValidatePostAccessAsync(postId, userId);

            if (!hasAccess)
            {
                // Mensaje normativo obligatorio asentado en el documento funcional
                TempData["ErrorMessage"] = "El contenido relacionado con esta notificación ya no se encuentra disponible para usted.";
                return RedirectToAction(nameof(Index));
            }

            if (post.UserId == Guid.Parse(userId))
            {
                return RedirectToAction("Index", "Home", new { postId = postId });
            }

            // 4. Redirección final exitosa: Enviamos el flujo al módulo de amigos filtrando por ese Post específico
            return RedirectToAction("Index", "Friends", new { postId = postId });
        }


    }
}