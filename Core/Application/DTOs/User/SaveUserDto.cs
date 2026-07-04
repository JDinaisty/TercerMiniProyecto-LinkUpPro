using Application.Dtos;

namespace Application.DTOs.User
{
    public class SaveUserDto : WriteDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string UserName { get; set; }
        public string? Phone { get; set; }
        public string? ProfilePicturePath { get; set; }
        public required bool IsActiveAccount { get; set; }
        public required string Role { get; set; } = "User";
        public required string Password { get; set; }

    }
}
