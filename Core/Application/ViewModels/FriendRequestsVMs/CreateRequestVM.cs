namespace Application.ViewModels
{
    /// <summary>
    /// ViewModel principal para la pantalla de Crear Nueva Solicitud.
    /// </summary>
    public class CreateRequestVM
    {
        public string? SearchUsername { get; set; }
        public List<EligibleUserVM> EligibleUsers { get; set; } = new();
    }
}
