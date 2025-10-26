using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.Domain.Entities;
using TobaccoShopPaymant.DAL.Interfaces;

namespace TobaccoShopPaymant.DAL.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<IEnumerable<Order>> GetByClientIdAsync(long clientId, CancellationToken cancellationToken = default);
        Task<Order?> GetWithDetailsAsync(long orderId, CancellationToken cancellationToken = default);
        Task<bool> UpdateStatusAsync(long orderId, OrderStatus status, CancellationToken cancellationToken = default);
        Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
        Task UpdateStatusAsync(long orderId, int v, CancellationToken cancellationToken);
        Task<bool> UpdateStatusAsync(long orderId, short status, CancellationToken cancellationToken);
    }
}
