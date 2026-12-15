
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace WorkSphere.Infrastructure.Identity
{
    public class IdentityDbRepository
    {
        private readonly string _connectionString;

        public IdentityDbRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is missing from configuration.");
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<T?> QuerySingleOrDefaultAsync<T>(
            string procedure,
            object? parameters = null)
        {
            await using var connection = CreateConnection();

            return await connection.QuerySingleOrDefaultAsync<T>(
                procedure,
                parameters,
                commandType: CommandType.StoredProcedure);
        }

        public async Task<IReadOnlyList<T>> QueryAsync<T>(
            string procedure,
            object? parameters = null)
        {
            await using var connection = CreateConnection();

            var result = await connection.QueryAsync<T>(
                procedure,
                parameters,
                commandType: CommandType.StoredProcedure);

            return result.AsList();
        }

        public async Task<int> ExecuteAsync(
            string procedure,
            object? parameters = null)
        {
            await using var connection = CreateConnection();

            return await connection.ExecuteAsync(
                procedure,
                parameters,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<T?> ExecuteScalarAsync<T>(
            string procedure,
            object? parameters = null)
        {
            await using var connection = CreateConnection();

            return await connection.ExecuteScalarAsync<T>(
                procedure,
                parameters,
                commandType: CommandType.StoredProcedure);
        }
    }
}
