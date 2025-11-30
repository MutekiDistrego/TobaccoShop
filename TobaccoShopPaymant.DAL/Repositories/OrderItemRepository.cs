using Dapper;
using Npgsql;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using TobaccoShopPaymant.DAL.Interfaces;
using TobaccoShopPaymant.Domain.Entities;

namespace TobaccoShopPaymant.DAL.Repositories
{
    public class OrderItemRepository : DapperRepository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(long orderId, CancellationToken cancellationToken = default)
        {
            var sql = $@"SELECT * FROM ""{_tableName}"" WHERE ""OrderId"" = @OrderId AND ""IsDeleted"" = false;";
            using var connection = CreateConnection();
            return await connection.QueryAsync<OrderItem>(
                new CommandDefinition(sql, new { OrderId = orderId }, cancellationToken: cancellationToken)
            );
        }

        public async Task CreateBulkAsync(IEnumerable<OrderItem> items, CancellationToken cancellationToken = default)
        {
            var sql = $@"
            INSERT INTO ""{_tableName}"" (""OrderId"", ""ProductId"", ""Quantity"", ""Price"")
            VALUES (@OrderId, @ProductId, @Quantity, @Price);";

            using var connection = CreateConnection();
            await connection.OpenAsync(cancellationToken);
            using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            try
            {
                await connection.ExecuteAsync(
                    new CommandDefinition(sql, items, transaction, cancellationToken: cancellationToken)
                );
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
