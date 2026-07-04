using Microsoft.AspNetCore.Http;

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
