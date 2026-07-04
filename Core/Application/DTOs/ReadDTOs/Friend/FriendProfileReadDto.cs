using Application.Dtos;

namespace Application.DTOs
{
    /// <summary>
    /// DTO para mostrar a un amigo en el listado o consultar su perfil.
    /// </summary>
    public record FriendProfileReadDto(
        Guid id, // Id del ApplicationUser (Amigo)
        string FirstName,
        string LastName,
        string UserName,
        string? ProfilePicturePath,
        int CommonFriendsCount
    ) : ReadDto(id);
}
