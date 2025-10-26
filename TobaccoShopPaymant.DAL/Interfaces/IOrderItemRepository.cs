using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.Domain.Entities;

namespace TobaccoShopPaymant.DAL.Interfaces
{
    public interface IOrderItemRepository : IRepository<OrderItem>
    {
        // Отримати всі позиції для конкретного замовлення
        Task<IEnumerable<OrderItem>> GetByOrderIdAsync(long orderId, CancellationToken cancellationToken = default);

        // Масова вставка позицій (наприклад, при створенні замовлення)
        Task CreateBulkAsync(IEnumerable<OrderItem> items, CancellationToken cancellationToken = default);
    }
}
