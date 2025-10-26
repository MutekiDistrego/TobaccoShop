using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.BLL.DTOs
{
    public record OrderPaymentDto(
        long OrderId,
        string PaymentIntentId,
        short Status,
        decimal Amount,
        DateTime? PaidAt
    );
}
