using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.DAL.Data;
using TobaccoShopPaymant.DAL.Interfaces;
using TobaccoShopPaymant.Domain.Entities;

namespace TobaccoShopPaymant.DAL.Repositories
{
    public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(long orderId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(oi => oi.OrderId == orderId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task CreateBulkAsync(IEnumerable<OrderItem> items, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddRangeAsync(items, cancellationToken);

        }
    }
}
