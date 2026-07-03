using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.AuthVMs
{
    public class UpdateVM
    {
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Phone { get; set; }
        public required string UserName { get; set; }
        public IFormFile? ProfilePicture { get; set; }
    }
}
