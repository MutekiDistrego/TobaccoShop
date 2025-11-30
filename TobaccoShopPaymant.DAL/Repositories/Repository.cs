using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TobaccoShopPaymant.DAL.Interfaces;

namespace TobaccoShopPaymant.DAL.Repositories
{
    public abstract class DapperRepository<T> : IRepository<T> where T : class
    {
        protected readonly string _connectionString;
        protected readonly string _tableName;

        protected DapperRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
 
            _tableName = typeof(T).Name.ToLower() + "s";
        }

        protected NpgsqlConnection CreateConnection()
            => new NpgsqlConnection(_connectionString);

        public virtual async Task<T?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var sql = $"SELECT * FROM \"{_tableName}\" WHERE \"id\" = @Id AND \"isdeleted\" = false";
            await using var connection = CreateConnection();
            await connection.OpenAsync(cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<T>(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken)
            );
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var sql = $"SELECT * FROM \"{_tableName}\" WHERE \"isdeleted\" = false";
            await using var connection = CreateConnection();
            await connection.OpenAsync(cancellationToken);

            return await connection.QueryAsync<T>(
                new CommandDefinition(sql, cancellationToken: cancellationToken)
            );
        }

        public virtual async Task<long> CreateAsync(T entity, CancellationToken cancellationToken = default)
        {
            var sql = GenerateInsertQuery();
            await using var connection = CreateConnection();
            await connection.OpenAsync(cancellationToken);

            return await connection.ExecuteScalarAsync<long>(
                new CommandDefinition(sql, entity, cancellationToken: cancellationToken)
            );
        }

        public virtual async Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            var sql = GenerateUpdateQuery();
            await using var connection = CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await connection.ExecuteAsync(
                new CommandDefinition(sql, entity, cancellationToken: cancellationToken)
            );

            return true;
        }

        public virtual async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
        {
            var sql = $"UPDATE \"{_tableName}\" SET \"isdeleted\" = true WHERE \"id\" = @Id";
            await using var connection = CreateConnection();
            await connection.OpenAsync(cancellationToken);

            await connection.ExecuteAsync(
                new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken)
            );

            return true;
        }

        private string GenerateInsertQuery()
        {
            var insertQuery = new StringBuilder($"INSERT INTO \"{_tableName}\" (");

            var properties = typeof(T).GetProperties()
                .Where(p => p.Name != "Id" &&
                            (!typeof(System.Collections.IEnumerable).IsAssignableFrom(p.PropertyType) || p.PropertyType == typeof(string)))
                .ToList();

            properties.ForEach(p => insertQuery.Append($"\"{p.Name.ToLower()}\","));
            insertQuery.Remove(insertQuery.Length - 1, 1).Append(") VALUES (");
            properties.ForEach(p => insertQuery.Append($"@{p.Name},"));
            insertQuery.Remove(insertQuery.Length - 1, 1).Append(") RETURNING \"id\";");

            return insertQuery.ToString();
        }

        private string GenerateUpdateQuery()
        {
            var updateQuery = new StringBuilder($"UPDATE \"{_tableName}\" SET ");

            var properties = typeof(T).GetProperties()
                .Where(p => p.Name != "Id" &&
                            (!typeof(System.Collections.IEnumerable).IsAssignableFrom(p.PropertyType) || p.PropertyType == typeof(string)))
                .ToList();

            properties.ForEach(p => updateQuery.Append($"\"{p.Name.ToLower()}\" = @{p.Name},"));
            updateQuery.Remove(updateQuery.Length - 1, 1).Append(" WHERE \"id\" = @Id");

            return updateQuery.ToString();
        }
    }
}
