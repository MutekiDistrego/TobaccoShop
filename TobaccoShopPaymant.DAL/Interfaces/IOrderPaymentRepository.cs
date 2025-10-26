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
        // Для 1:1 зв'язку OrderPayment PK/FK до Order, достатньо GetByIdAsync. 
        // Додаткових методів може не бути, оскільки OrderId = PaymentId.

        // Якщо потрібно: Отримати оплату за ID зовнішньої системи
        Task<OrderPayment?> GetByIntentIdAsync(string paymentIntentId, CancellationToken cancellationToken = default);
    }
}
