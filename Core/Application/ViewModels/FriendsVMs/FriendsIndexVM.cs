using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    /// <summary>
    /// ViewModel principal para la vista Index de Amigos (Resumen, Publicaciones y Listado).
    /// </summary>
    public class FriendsIndexVM
    {
        // Indicadores de Resumen
        public int TotalFriendsCount { get; set; }
        public int AvailablePostsCount { get; set; }

        // Control de UI (Para recordar en qué pestaña estábamos al hacer una búsqueda)
        public string ActiveTab { get; set; } = "posts";

        // Filtros (Para mantener los valores seleccionados en los inputs de la vista)
        public string? SearchText { get; set; }
        public string? FriendId { get; set; }
        public string? ContentType { get; set; }
        public string? FriendSearch { get; set; }

        // Listados de Resultados
        // NOTA: Se asume que ya tienes un PostViewModel general que reutilizas para el Feed
        public List<PostViewModel> FriendsPosts { get; set; } = new(); 

        public List<FriendItemVM> FriendsList { get; set; } = new();

        // Listado específico para llenar el Dropdown (Select) del filtro de "Amigo específico"
        public List<FriendItemVM> ActiveFriendsDropdown { get; set; } = new();
    }
}
