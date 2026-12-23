using System.Data.Common;

namespace IsyApp.Infrastructure.Data;

public interface IDbConnectionFactory
{
    DbConnection Create();
}
