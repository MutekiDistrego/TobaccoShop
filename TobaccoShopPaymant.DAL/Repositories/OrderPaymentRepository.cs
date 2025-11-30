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
    public class OrderPaymentRepository : DapperRepository<OrderPayment>, IOrderPaymentRepository
    {
        public OrderPaymentRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<OrderPayment?> GetByIntentIdAsync(string paymentIntentId, CancellationToken cancellationToken = default)
        {
            var sql = $@"
            SELECT * FROM ""{_tableName}"" 
            WHERE ""PaymentIntentId"" = @PaymentIntentId
              AND ""IsDeleted"" = false
            LIMIT 1;";

            using var connection = CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<OrderPayment>(
                new CommandDefinition(sql, new { PaymentIntentId = paymentIntentId }, cancellationToken: cancellationToken)
            );
        }
    }

}
