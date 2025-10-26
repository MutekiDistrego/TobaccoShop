using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.Domain.Entities
{
    [Table("orderitems")]
    public class OrderItem
    {
        [Column("id")]
        public long Id { get; set; }

        [Column("orderid")]
        public long OrderId { get; set; }

        [Column("productid")]
        public long ProductId { get; set; }

        [Column("productname")]
        public required string ProductName { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("price")]
        public decimal Price { get; set; }

        public Order Order { get; set; } = null!;
    }
}
