using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.Domain.Entities;

namespace TobaccoShopPaymant.DAL.Interfaces
{
    public interface IOrderPaymentRepository : IRepository<OrderPayment>
    {
        Task<OrderPayment?> GetByIntentIdAsync(string paymentIntentId, CancellationToken cancellationToken = default);
    }
}
