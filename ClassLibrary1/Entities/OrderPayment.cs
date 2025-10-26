using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.Domain.Entities
{

    [Table("orderpayments")] 
    public class OrderPayment
    {
        [Key]
        [Column("orderid")]
        public long OrderId { get; set; } 

        [Column("paymentintentid")]
        public string PaymentIntentId { get; set; } = string.Empty;

        [Column("status")]
        public short Status { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("paidat")]
        public DateTime? PaidAt { get; set; }

        public Order Order { get; set; } = null!;
    }
}
