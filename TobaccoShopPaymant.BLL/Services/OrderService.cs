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
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private const short InitialStatus = 0; 

        public OrderService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<OrderDto> GetOrderDetailsAsync(long orderId, CancellationToken cancellationToken = default)
        {
            var order = await _uow.Orders.GetWithDetailsAsync(orderId, cancellationToken);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {orderId} not found.");
            }
            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<OrderDto>> GetClientOrdersAsync(long clientId, CancellationToken cancellationToken = default)
        {
            var orders = await _uow.Orders.GetByClientIdAsync(clientId, cancellationToken);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto> CreateOrderAsync(OrderCreateDto dto, CancellationToken cancellationToken = default)
        {
            if (await _uow.Clients.GetByIdAsync(dto.ClientId, cancellationToken) == null)
            {
                throw new KeyNotFoundException($"Client with ID {dto.ClientId} not found. Cannot create order.");
            }

            var order = new Order
            {
                ClientId = dto.ClientId,
                Status = InitialStatus,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false,
                // Розрахунок TotalAmount
                TotalAmount = dto.Items.Sum(i => i.Quantity * i.Price),
                Items = _mapper.Map<List<OrderItem>>(dto.Items)
            };

            await _uow.BeginTransactionAsync(cancellationToken);
            try
            {
                await _uow.Orders.CreateAsync(order, cancellationToken);
           
                foreach (var item in order.Items)
                {
                    item.OrderId = order.Id;
                }
                await _uow.OrderItems.CreateBulkAsync(order.Items, cancellationToken);

                await _uow.CommitAsync(cancellationToken);

            }
            catch (Exception)
            {
                await _uow.RollbackAsync(cancellationToken);
                throw;
            }

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<bool> UpdateOrderStatusAsync(long orderId, short status, CancellationToken cancellationToken = default)
        {

            var success = await _uow.Orders.UpdateStatusAsync(orderId, status: status, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            if (!success)
            {
                throw new KeyNotFoundException($"Order with ID {orderId} not found for status update.");
            }

            return success;
        }
    }
}
