using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace IsyApp.Infrastructure.Data;

public sealed class SqlConnectionFactory(string connectionString) : IDbConnectionFactory
{
    public DbConnection Create() => new SqlConnection(connectionString);
}
