using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.Domain.Entities
{
    // /Entities/Order.cs

    public class Order
    {
        public long Id { get; set; }
        public long ClientId { get; set; } // Foreign Key
        public short Status { get; set; } // 0: Pending, 1: Confirmed, 2: Shipped, 3: Completed, 4: Cancelled
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; } // DateTime? (nullable)
        public bool IsDeleted { get; set; }

        // Навігаційні властивості
        public Client Client { get; set; } = null!;
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public OrderPayment? Payment { get; set; } // 1:1, може бути null
    }
}
