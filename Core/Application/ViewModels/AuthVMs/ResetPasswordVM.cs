namespace Application.ViewModels.AuthVMs
{
    public class ResetPasswordVM
    {
        public required string UserId { get; set; }
        public required string token { get; set; }
        public required string NewPassword { get; set; }
    }
}
