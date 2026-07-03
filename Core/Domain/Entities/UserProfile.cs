using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class UserProfile : BaseEntity
    {
        public Guid ApplicationUserId { get; set; }
        public required string FirstName { get; set; } = string.Empty;
        public required string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; }
        public string? ProfilePicturePath { get; set; }

    }
}
