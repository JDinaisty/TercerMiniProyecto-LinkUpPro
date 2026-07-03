using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
