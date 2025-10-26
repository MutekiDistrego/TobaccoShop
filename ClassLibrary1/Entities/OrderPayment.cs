using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.Domain.Entities
{
    public class OrderPayment
    {
        // Одночасно Primary Key та Foreign Key
        public long OrderId { get; set; }

        public required string PaymentIntentId { get; set; }
        public short Status { get; set; } // 0: Pending, 1: Success, 2: Failed
        public decimal Amount { get; set; }
        public DateTime? PaidAt { get; set; } // DateTime? (nullable)

        // Навігаційна властивість
        public Order Order { get; set; } = null!;
    }
}
