using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Application.Interfaces.Services;
using Application.ViewModels;

namespace WebApp.ViewComponents
{
    /// <summary>
    /// Componente de vista (ViewComponent) responsable de renderizar la barra lateral de navegación.
    /// Su lógica backend se encarga de consultar los servicios para obtener en tiempo de carga
    /// la cantidad de solicitudes de amistad pendientes y notificaciones no leídas del usuario actual.
    /// </summary>
    public class SidebarViewComponent : ViewComponent
    {

        private readonly INotificationService _notificationService;
        private readonly IFriendRequestService _friendRequestService;

        
        public SidebarViewComponent(INotificationService notificationService, IFriendRequestService friendRequestService)
        {
            _notificationService = notificationService;
            _friendRequestService = friendRequestService;
        }
        

        /// <summary>
        /// Método principal que se ejecuta al invocar el componente desde el Layout.
        /// </summary>
        /// <returns>La vista del componente con el modelo de datos (conteos de badges).</returns>
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // 1. Obtener el ID del usuario autenticado actual
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Valores por defecto
            int unreadNotifications = 0;
            int pendingRequests = 0;

            if (!string.IsNullOrEmpty(userId))
            {
                // 2. Consultar conteos reales (Lógica asíncrona simulada)
                unreadNotifications = await _notificationService.GetUnreadCountAsync(userId);
                pendingRequests = await _friendRequestService.GetPendingCountAsync(userId);
            }

            // 3. Crear un objeto o diccionario para enviar a la vista
            var model = new SidebarVM
            {
                UnreadNotificationsCount = unreadNotifications,
                PendingRequestsCount = pendingRequests
            };

            return View(model);
        }
    }
}