using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.BLL.DTOs
{
    public record OrderItemDto(
    long Id,
    long ProductId,
    string ProductName,
    int Quantity,
    decimal Price
);
}
