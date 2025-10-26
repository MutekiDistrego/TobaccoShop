using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.BLL.DTOs;

namespace TobaccoShopPaymant.BLL.Services
{
    public interface IOrderService
    {
        Task<OrderDto> GetOrderDetailsAsync(long orderId, CancellationToken cancellationToken = default);
        Task<IEnumerable<OrderDto>> GetClientOrdersAsync(long clientId, CancellationToken cancellationToken = default);
        Task<OrderDto> CreateOrderAsync(OrderCreateDto dto, CancellationToken cancellationToken = default);
        Task<bool> UpdateOrderStatusAsync(long orderId, short status, CancellationToken cancellationToken = default);
    }
}
