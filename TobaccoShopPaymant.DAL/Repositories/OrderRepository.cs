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
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetByClientIdAsync(long clientId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(o => o.ClientId == clientId)
                .OrderByDescending(o => o.CreatedAt)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Order?> GetWithDetailsAsync(long orderId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(o => o.Client)
                .Include(o => o.Items)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);
        }

        public async Task<bool> UpdateStatusAsync(long orderId, short status, CancellationToken cancellationToken = default)
        {
            var result = await _context.Orders
                .Where(o => o.Id == orderId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(o => o.Status, status)
                    .SetProperty(o => o.UpdatedAt, DateTime.UtcNow),
                    cancellationToken
                );
            return result > 0;
        }
        public async Task<bool> UpdateStatusAsync(long orderId, object status, CancellationToken cancellationToken = default)
        {
            var shortStatus = (short)status;

            return await _context.Orders
                .Where(o => o.Id == orderId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(o => o.Status, shortStatus)
                    .SetProperty(o => o.UpdatedAt, DateTime.UtcNow),
                    cancellationToken
                ) > 0;
        }

        public async Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(o => o.CreatedAt >= from && o.CreatedAt < to)
                .OrderBy(o => o.CreatedAt)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public Task<bool> UpdateStatusAsync(long orderId, OrderStatus status, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task UpdateStatusAsync(long orderId, int v, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
