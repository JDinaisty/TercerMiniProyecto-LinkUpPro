using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;
using Domain.Entities;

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
