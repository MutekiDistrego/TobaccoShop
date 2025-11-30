using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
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
    public class OrderRepository : DapperRepository<Order>, IOrderRepository
    {
        public OrderRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<IEnumerable<Order>> GetByClientIdAsync(long clientId, CancellationToken cancellationToken = default)
        {
            var sql = $@"
            SELECT * FROM ""{_tableName}""
            WHERE ""ClientId"" = @ClientId
              AND ""IsDeleted"" = false
            ORDER BY ""CreatedAt"" DESC;";

            using var connection = CreateConnection();
            return await connection.QueryAsync<Order>(
                new CommandDefinition(sql, new { ClientId = clientId }, cancellationToken: cancellationToken)
            );
        }

        public async Task<Order?> GetWithDetailsAsync(long orderId, CancellationToken cancellationToken = default)
        {
            var sql = $@"
            SELECT o.*, 
                   c.""Id"", c.""FirstName"", c.""LastName"", c.""Email"",
                   op.""Id"", op.""PaymentIntentId"", op.""Amount"",
                   oi.""Id"", oi.""ProductId"", oi.""Quantity"", oi.""Price""
            FROM ""{_tableName}"" o
            LEFT JOIN ""Clients"" c ON o.""ClientId"" = c.""Id""
            LEFT JOIN ""OrderPayments"" op ON op.""OrderId"" = o.""Id""
            LEFT JOIN ""OrderItems"" oi ON oi.""OrderId"" = o.""Id""
            WHERE o.""Id"" = @OrderId
              AND o.""IsDeleted"" = false;";

            using var connection = CreateConnection();
            var orderDict = new Dictionary<long, Order>();

            var result = await connection.QueryAsync<Order, Client, OrderPayment, OrderItem, Order>(
                new CommandDefinition(sql, new { OrderId = orderId }, cancellationToken: cancellationToken),
                (o, c, op, oi) =>
                {
                    if (!orderDict.TryGetValue(o.Id, out var currentOrder))
                    {
                        currentOrder = o;
                        currentOrder.Client = c;
                        currentOrder.Payment = op;
                        currentOrder.Items = new List<OrderItem>();
                        orderDict.Add(o.Id, currentOrder);
                    }

                    if (oi != null)
                        currentOrder.Items.Add(oi);

                    return currentOrder;
                },
                splitOn: "Id,Id,Id"
            );

            return orderDict.Values.FirstOrDefault();
        }

        public async Task<bool> UpdateStatusAsync(long orderId, short status, CancellationToken cancellationToken = default)
        {
            var sql = $@"
            UPDATE ""{_tableName}""
            SET ""Status"" = @Status,
                ""UpdatedAt"" = @UpdatedAt
            WHERE ""Id"" = @OrderId
              AND ""IsDeleted"" = false;";

            using var connection = CreateConnection();
            var affected = await connection.ExecuteAsync(
                new CommandDefinition(sql, new { Status = status, UpdatedAt = DateTime.UtcNow, OrderId = orderId }, cancellationToken: cancellationToken)
            );

            return affected > 0;
        }

        public Task<bool> UpdateStatusAsync(long orderId, OrderStatus status, CancellationToken cancellationToken = default)
            => UpdateStatusAsync(orderId, (short)status, cancellationToken);

        public async Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
        {
            var sql = $@"
            SELECT * FROM ""{_tableName}""
            WHERE ""CreatedAt"" >= @From
              AND ""CreatedAt"" < @To
              AND ""IsDeleted"" = false
            ORDER BY ""CreatedAt"" ASC;";

            using var connection = CreateConnection();
            return await connection.QueryAsync<Order>(
                new CommandDefinition(sql, new { From = from, To = to }, cancellationToken: cancellationToken)
            );
        }
    }
}
