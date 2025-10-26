using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.BLL.DTOs
{
    public class PaymentProcessDto
    {
        public required string PaymentIntentId { get; set; }
        public decimal Amount { get; set; }
    }
}
