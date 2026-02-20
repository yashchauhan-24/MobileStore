using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;   

namespace MobileStore.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")] 
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public int CategoryId { get; set; }

        [Display(Name = "Image")]
        public string ImageUrl { get; set; } = "/images/no-image.jpg"; 

        public DateTime CreatedAt { get; set; } = DateTime.Now;
       
        public Category? Category { get; set; } // nullable
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}