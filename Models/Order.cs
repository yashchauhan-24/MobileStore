using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace MobileStore.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string ShippingAddress { get; set; }

        // Navigation properties
        public IdentityUser User { get; set; }
        
        public string? PaymentMethod { get; set; }  
        

        public ICollection<OrderItem> OrderItems { get; set; }  // collection
    }
}