using System.ComponentModel.DataAnnotations;

namespace GlamourGlow.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public int UserId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(200)]
        public string? Title { get; set; }

        [StringLength(5000)]
        public string? Body { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Product? Product { get; set; }
        public User? User { get; set; }
    }
}
