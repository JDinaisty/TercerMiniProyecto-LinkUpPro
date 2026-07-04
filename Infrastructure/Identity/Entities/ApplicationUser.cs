using Microsoft.AspNetCore.Identity;

namespace Identity.Entities
{
    /// <summary>
    /// Usuario de la aplicación extendiendo IdentityUser para ASP.NET Core Identity.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required bool IsActiveAccount { get; set; }
        public string? ProfilePicturePath { get; set; }
    }
}
