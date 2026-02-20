using mobile_store.Models;
using System.ComponentModel.DataAnnotations;

namespace MobileStore.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        // Navigation
        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}