using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TobaccoShopPaymant.BLL.DTOs
{
    public class OrderCreateDto
    {
        [Required]
        public long ClientId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Order must contain at least one item.")]
        public required IEnumerable<OrderItemCreateDto> Items { get; set; }

        public string? DeliveryAddress { get; set; }
    }
}
