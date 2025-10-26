using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.Domain.Entities
{
    [Table("orders")]
    public class Order
    {
        [Column("id")]
        public long Id { get; set; }

        [Column("clientid")]
        public long ClientId { get; set; }

        [Column("status")]
        public short Status { get; set; } 

        [Column("totalamount")]
        public decimal TotalAmount { get; set; }

        [Column("createdat")]
        public DateTime CreatedAt { get; set; }

        [Column("updatedat")]
        public DateTime? UpdatedAt { get; set; }

        [Column("isdeleted")]
        public bool IsDeleted { get; set; }
        public Client Client { get; set; } = null!;
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public OrderPayment? Payment { get; set; } 
    }
}
