using System;

namespace Shared.DTOs
{
    public class MatchItemDto
    {
        public Guid Id { get; set; }
        public string OpponentName { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public double DurationHours { get; set; }
        public string Result { get; set; }
        public string WinnerName { get; set; }
    }

}