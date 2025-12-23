using System.ComponentModel.DataAnnotations;

namespace Rent.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal DailyPrice { get; set; }

        // Навигация
        public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
