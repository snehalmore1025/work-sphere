
using System.Data;
using Dapper;
using WorkSphere.Web.Data;

namespace WorkSphere.Web.Services
{
    public class AuditLogService
    {
        private readonly DbConnectionFactory _connectionFactory;

        public AuditLogService(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task LogAsync(
            string userName,
            string action,
            string details)
        {
            await using var connection =
                _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await connection.ExecuteAsync(
                "dbo.sp_AddAuditLog",
                new
                {
                    UserName = userName,
                    Action = action,
                    Details = details
                },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
