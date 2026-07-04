namespace Application.DTOs.User
{
    public class LoginDto
    {
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public required bool keepSecionActive { get; set; }
    }
}
