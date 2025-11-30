using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TobaccoShopPaymant.DAL.Data;
using TobaccoShopPaymant.DAL.Interfaces;

namespace TobaccoShopPaymant.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IConfiguration _configuration;

        private IClientRepository? _clientRepository;
        private IOrderRepository? _orderRepository;
        private IOrderItemRepository? _orderItemRepository;
        private IOrderPaymentRepository? _paymentRepository;

        public UnitOfWork(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IClientRepository Clients => _clientRepository ??= new ClientRepository(_configuration);
        public IOrderRepository Orders => _orderRepository ??= new OrderRepository(_configuration);
        public IOrderItemRepository OrderItems => _orderItemRepository ??= new OrderItemRepository(_configuration);
        public IOrderPaymentRepository Payments => _paymentRepository ??= new OrderPaymentRepository(_configuration);

        public Task BeginTransactionAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RollbackAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public void Dispose() { }
    }
}
