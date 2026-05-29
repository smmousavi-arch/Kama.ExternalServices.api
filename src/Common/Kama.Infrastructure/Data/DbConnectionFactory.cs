using System.Data.Common;
using Kama.Application.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Kama.Infrastructure.Data;

internal sealed class DbConnectionFactory(
    IConfiguration configuration)
    : IDbConnectionFactory

{
    public async ValueTask<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        string connectionString = configuration.GetConnectionString("Database");

        var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        return connection;
    }
}
