using System.ComponentModel.DataAnnotations;

namespace GlamourGlow.Models
{
    public class Address
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(200)]
        public string Street { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [StringLength(100)]
        public string? State { get; set; }

        [Required]
        [StringLength(20)]
        public string ZipCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        public bool IsDefault { get; set; }

        [StringLength(50)]
        public string? Label { get; set; }

        // Navigation property
        public User? User { get; set; }
    }
}
