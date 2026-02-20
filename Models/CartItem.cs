using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileStore.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        // Navigation property
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        // Calculated property - database mein store nahi hota
        [NotMapped]
        public decimal Total => Price * Quantity;
    }
}