using Domain.Enums;

namespace Application.ViewModels
{
    public class ReactionViewModel
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty; // Útil para mostrar quién reaccionó
        public ReactionType Type { get; set; }
    }
}
