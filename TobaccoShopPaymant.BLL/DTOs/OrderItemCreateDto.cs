using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.BLL.DTOs
{
    public record OrderItemCreateDto(
    [Required] long ProductId,
    [Required] string ProductName,
    [Required][Range(1, int.MaxValue)] int Quantity,
    [Required][Range(0.01, double.MaxValue)] decimal Price
);
}
