using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGivers.ReliefSystem.Models
{
    public class Volunteer
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string Skills { get; set; } = "";

        public string Availability { get; set; } = "";

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}
