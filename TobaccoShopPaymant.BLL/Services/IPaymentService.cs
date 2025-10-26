using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.BLL.DTOs;

namespace TobaccoShopPaymant.BLL.Services
{
    public interface IPaymentService
    {
        Task<OrderPaymentDto> GetPaymentDetailsByOrderIdAsync(long orderId, CancellationToken cancellationToken = default);
        Task<OrderPaymentDto> ProcessPaymentAsync(long orderId, decimal amount, string paymentIntentId, CancellationToken cancellationToken = default);
    }
}
