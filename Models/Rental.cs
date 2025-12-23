using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rent.Models
{
    public class Rental
    {
        public int Id { get; set; }

        [Required]
        public int EquipmentId { get; set; }

        [Required]
        public int ClientId { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public Equipment? Equipment { get; set; } = null!;
        public Client? Client { get; set; } = null!;

        [NotMapped]
        public int Days => (EndDate.ToDateTime(TimeOnly.MinValue) - StartDate.ToDateTime(TimeOnly.MinValue)).Days + 1;

        [NotMapped]
        public decimal TotalPrice => Days * (Equipment?.DailyPrice ?? 0);

    }
}
