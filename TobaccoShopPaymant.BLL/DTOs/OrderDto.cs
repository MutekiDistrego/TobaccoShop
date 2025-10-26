using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.BLL.DTOs
{
    public record OrderDto(
        long Id,
        long ClientId,
        short Status,
        decimal TotalAmount,
        DateTime CreatedAt,

        IEnumerable<OrderItemDto> Items,
        OrderPaymentDto? Payment,
        ClientDto Client 
    );
}
