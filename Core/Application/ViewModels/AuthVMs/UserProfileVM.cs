using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels
{
    public class UserProfileVM
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string UserName { get; set; }
        public string? Phone { get; set; }
        public List<string>? Roles { get; set; }

        [Display(Name = "Foto de Perfil")]
        public string? ProfilePicturePath { get; set; }
        public required bool IsActiveAccount { get; set; } = false;

    }
}
