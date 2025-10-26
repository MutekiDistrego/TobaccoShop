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
        // Отримати всі замовлення клієнта
        Task<IEnumerable<Order>> GetByClientIdAsync(long clientId, CancellationToken cancellationToken = default);

        // Отримати замовлення з позиціями та клієнтом (для деталізації)
        Task<Order?> GetWithDetailsAsync(long orderId, CancellationToken cancellationToken = default);

        // Оновити статус замовлення
        Task<bool> UpdateStatusAsync(long orderId, OrderStatus status, CancellationToken cancellationToken = default);

        // Отримати замовлення, створені в діапазоні дат
        Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    }
}
