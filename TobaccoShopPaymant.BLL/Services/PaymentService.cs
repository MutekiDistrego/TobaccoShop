using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.BLL.DTOs;
using TobaccoShopPaymant.DAL.Interfaces;
using TobaccoShopPaymant.Domain.Entities;

namespace TobaccoShopPaymant.BLL.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public PaymentService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<OrderPaymentDto> GetPaymentDetailsByOrderIdAsync(long orderId, CancellationToken cancellationToken = default)
        {
            var payment = await _uow.Payments.GetByIdAsync(orderId, cancellationToken);

            if (payment == null)
            {
                throw new KeyNotFoundException($"Payment for Order ID {orderId} not found.");
            }
            return _mapper.Map<OrderPaymentDto>(payment);
        }

        public async Task<OrderPaymentDto> ProcessPaymentAsync(long orderId, decimal amount, string paymentIntentId, CancellationToken cancellationToken = default)
        {
            var order = await _uow.Orders.GetByIdAsync(orderId, cancellationToken);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {orderId} not found.");
            }
            if (order.TotalAmount != amount)
            {
                throw new InvalidOperationException("Payment amount mismatch with order total.");
            }

            var payment = await _uow.Payments.GetByIdAsync(orderId, cancellationToken);
            bool isNew = payment == null;

            if (isNew)
            {
                payment = new OrderPayment
                {
                    OrderId = orderId,
                    PaymentIntentId = paymentIntentId,
                    Amount = amount,
                    Status = 1, 
                    PaidAt = DateTime.UtcNow
                };
                await _uow.Payments.CreateAsync(payment, cancellationToken);
            }
            else
            {
                payment.Status = 1; 
                payment.PaidAt = DateTime.UtcNow;
                await _uow.Payments.UpdateAsync(payment, cancellationToken);
            }

            await _uow.Orders.UpdateStatusAsync(orderId, 2, cancellationToken); // Наприклад, 2: Paid

            await _uow.SaveChangesAsync(cancellationToken);

            return _mapper.Map<OrderPaymentDto>(payment);
        }
    }
}
