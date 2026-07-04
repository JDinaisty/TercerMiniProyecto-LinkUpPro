using Application.Dtos;

namespace Application.DTOs.User
{
    public class UpdateUserDto : WriteDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public string? Phone { get; set; }
        public string? ProfilePicturePath { get; set; }
        public required bool IsActiveAccount { get; set; }
        public required string Role { get; set; } = "User";
    }
}
