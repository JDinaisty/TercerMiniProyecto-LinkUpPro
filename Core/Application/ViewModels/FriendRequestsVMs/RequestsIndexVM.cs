namespace Application.ViewModels
{
    /// <summary>
    /// ViewModel principal para la vista Index de Solicitudes (Recibidas y Enviadas).
    /// Corresponde al modelo de la vista seleccionada en el Canvas.
    /// </summary>
    public class RequestsIndexVM
    {
        public int PendingCount { get; set; }
        public List<ReceivedRequestVM> ReceivedRequests { get; set; } = new();
        public List<SentRequestVM> SentRequests { get; set; } = new();
    }
}
