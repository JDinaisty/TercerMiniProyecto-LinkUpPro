using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.User
{
    public class UserDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required bool IsEmailConfirmed { get; set; }
        public required string UserName { get; set; }
        public required string Phone {  get; set; }
        public required bool IsActiveAccount { get; set; }
        public string? ProfilePicturePath { get; set; }
        public required string Role { get; set; }
    }
}
