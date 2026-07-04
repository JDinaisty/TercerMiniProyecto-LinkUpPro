using Application.Dtos;

namespace Application.DTOs
{
    /// <summary>
    /// DTO para el buscador de nuevos amigos (Listado de personas a las que les podemos enviar solicitud).
    /// </summary>
    public record EligibleUserReadDto(
        Guid id, // Id del usuario (ApplicationUser.Id)
        string FullName,
        string UserName,
        string? ProfilePictureUrl,
        int CommonFriendsCount
    ) : ReadDto(id);
}
