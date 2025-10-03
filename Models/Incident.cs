using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGivers.ReliefSystem.Models
{
    public class Incident
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = "";

        [Required]
        public string Category { get; set; } = ""; // Flood/Fire/Drought

        [Required]
        public string Severity { get; set; } = "Low"; // Low/Moderate/High

        public string Status { get; set; } = "New";  // New/In Review/Closed

        public string? City { get; set; }
        public string? Province { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
