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
    public class ClientRepository : DapperRepository<Client>, IClientRepository
    {
        public ClientRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<Client?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            var sql = $"SELECT * FROM {_tableName} WHERE email = @Email AND isdeleted = false LIMIT 1;";
            await using var connection = CreateConnection();
            await connection.OpenAsync(cancellationToken);

            return await connection.QueryFirstOrDefaultAsync<Client>(
                new CommandDefinition(sql, new { Email = email }, cancellationToken: cancellationToken)
            );
        }

        public async Task<IEnumerable<Client>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
        {
            var term = $"%{searchTerm.ToLower()}%";
            var sql = $@"
                SELECT * FROM {_tableName}
                WHERE (LOWER(first_name) LIKE @Term OR LOWER(last_name) LIKE @Term OR LOWER(email) LIKE @Term)
                  AND isdeleted = false;";

            await using var connection = CreateConnection();
            await connection.OpenAsync(cancellationToken);

            return await connection.QueryAsync<Client>(
                new CommandDefinition(sql, new { Term = term }, cancellationToken: cancellationToken)
            );
        }
    }
}
