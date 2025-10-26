using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.Domain.Entities
{
    // /Entities/OrderItem.cs

    public class OrderItem
    {
        public long Id { get; set; }
        public long OrderId { get; set; } // Foreign Key

        // Дублювання даних з CatalogService
        public long ProductId { get; set; }
        public required string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        // Навігаційна властивість
        public Order Order { get; set; } = null!;
    }
}
