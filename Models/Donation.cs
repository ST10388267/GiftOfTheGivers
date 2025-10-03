using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGivers.ReliefSystem.Models
{
    public class Donation
    {
        public int Id { get; set; }

        [Required]
        public string ItemName { get; set; } = "";

        [Required]
        public string Type { get; set; } = ""; // Food, Clothing, Medical

        public decimal Quantity { get; set; }

        public string Unit { get; set; } = "Units";

        public string Status { get; set; } = "Pledged"; // Pledged/Received

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
