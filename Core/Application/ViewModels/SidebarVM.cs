namespace Application.ViewModels
{
    public class SidebarVM
    {
        public int PendingRequestsCount { get; set; }
        public int UnreadNotificationsCount { get; set; }

        // Si en el futuro necesitas más datos globales en el menú (ej. foto de perfil), los agregas aquí
    }
}